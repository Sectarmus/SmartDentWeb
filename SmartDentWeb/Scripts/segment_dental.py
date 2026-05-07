import os
import torch
import torch.nn as nn
from torchvision import transforms
import cv2
import numpy as np
import sys

# Configurations
class Config:
    DEVICE = torch.device("cuda" if torch.cuda.is_available() else "cpu")
    IMG_SIZE = 256
    NUM_CLASSES = 33  # Number of output classes (0-32)

# Dataset class for Teeth segmentation
class TeethDataset:
    def __init__(self, image_path, img_size=256):
        self.image_path = image_path
        self.img_size = img_size
        self.to_tensor = transforms.ToTensor()

    def get_image(self):
        image = cv2.imread(self.image_path)
        if image is None:
            raise ValueError("Görüntü yüklenemedi: " + self.image_path)
        image = cv2.cvtColor(image, cv2.COLOR_BGR2RGB)
        image = cv2.resize(image, (self.img_size, self.img_size), interpolation=cv2.INTER_LINEAR)
        return self.to_tensor(image)

# U-Net Model definition
class UNet(nn.Module):
    def __init__(self, in_channels=3, out_channels=33):
        super(UNet, self).__init__()

        def conv_block(in_c, out_c):
            return nn.Sequential(
                nn.Conv2d(in_c, out_c, 3, padding=1),
                nn.BatchNorm2d(out_c),
                nn.ReLU(inplace=True),
                nn.Conv2d(out_c, out_c, 3, padding=1),
                nn.BatchNorm2d(out_c),
                nn.ReLU(inplace=True)
            )

        self.pool = nn.MaxPool2d(2, 2)

        self.encoder1 = conv_block(in_channels, 32)
        self.encoder2 = conv_block(32, 64)
        self.encoder3 = conv_block(64, 128)
        self.encoder4 = conv_block(128, 256)  # conv2d_block yerine conv_block kullanıldı

        self.bottleneck = conv_block(256, 512)

        self.upconv4 = nn.ConvTranspose2d(512, 256, 2, stride=2)
        self.decoder4 = conv_block(512, 256)
        self.upconv3 = nn.ConvTranspose2d(256, 128, 2, stride=2)
        self.decoder3 = conv_block(256, 128)
        self.upconv2 = nn.ConvTranspose2d(128, 64, 2, stride=2)
        self.decoder2 = conv_block(128, 64)
        self.upconv1 = nn.ConvTranspose2d(64, 32, 2, stride=2)
        self.decoder1 = conv_block(64, 32)

        self.final = nn.Conv2d(32, out_channels, kernel_size=1)

    def forward(self, x):
        enc1 = self.encoder1(x)
        enc2 = self.encoder2(self.pool(enc1))
        enc3 = self.encoder3(self.pool(enc2))
        enc4 = self.encoder4(self.pool(enc3))

        bottleneck = self.bottleneck(self.pool(enc4))

        dec4 = self.upconv4(bottleneck)
        if dec4.size()[2:] != enc4.size()[2:]:
            raise ValueError("dec4 ve enc4 boyutları uyuşmuyor")
        dec4 = torch.cat([dec4, enc4], dim=1)
        dec4 = self.decoder4(dec4)

        dec3 = self.upconv3(dec4)
        if dec3.size()[2:] != enc3.size()[2:]:
            raise ValueError("dec3 ve enc3 boyutları uyuşmuyor")
        dec3 = torch.cat([dec3, enc3], dim=1)
        dec3 = self.decoder3(dec3)

        dec2 = self.upconv2(dec3)
        if dec2.size()[2:] != enc2.size()[2:]:
            raise ValueError("dec2 ve enc2 boyutları uyuşmuyor")
        dec2 = torch.cat([dec2, enc2], dim=1)
        dec2 = self.decoder2(dec2)

        dec1 = self.upconv1(dec2)
        if dec1.size()[2:] != enc1.size()[2:]:
            raise ValueError("dec1 ve enc1 boyutları uyuşmuyor")
        dec1 = torch.cat([dec1, enc1], dim=1)
        dec1 = self.decoder1(dec1)

        return self.final(dec1)

# Model loading function
def load_model(model_path, device):
    model = UNet().to(device)
    state_dict = torch.load(model_path, map_location=device)
    # Modelin beklediği ve checkpoint'teki anahtarları kontrol et
    print("Checkpoint'teki anahtarlar:", list(state_dict.keys())[:10])  # İlk 10 anahtarı yazdır
    print("Modelin beklediği anahtarlar:", list(model.state_dict().keys())[:10])  # İlk 10 anahtarı yazdır
    model.load_state_dict(state_dict, strict=True)  # strict=True ile tam uyumluluk kontrolü
    model.eval()
    return model

# Segmentasyon sonucunu kaydet
def save_segmented_result(model, image_path, output_path, device="cuda"):
    dataset = TeethDataset(image_path)
    image = dataset.get_image().unsqueeze(0).to(device)

    with torch.no_grad():
        output = model(image)
        pred = torch.argmax(output, dim=1).squeeze().cpu().numpy()

    input_image = cv2.imread(image_path)
    if input_image is None:
        raise ValueError("Girdi görüntüsü yüklenemedi: " + image_path)
    input_image = cv2.resize(input_image, (256, 256), interpolation=cv2.INTER_LINEAR)
    seg_mask = np.zeros_like(input_image)
    seg_mask[pred > 0] = [0, 0, 255]  # Segment edilmiş bölgeleri kırmızı yap
    result_image = cv2.addWeighted(input_image, 0.7, seg_mask, 0.3, 0.0)

    cv2.imwrite(output_path, cv2.cvtColor(result_image, cv2.COLOR_RGB2BGR))
    return output_path

# Main execution
if __name__ == "__main__":
    if len(sys.argv) != 4:
        print("Kullanım: python segment_dental.py <model_path> <input_image> <output_image>")
        sys.exit(1)

    model_path = sys.argv[1]
    input_image = sys.argv[2]
    output_image = sys.argv[3]

    try:
        model = load_model(model_path, Config.DEVICE)
        result_path = save_segmented_result(model, input_image, output_image, Config.DEVICE)
        print(result_path)
    except Exception as e:
        print(f"Hata: {str(e)}")
        sys.exit(1)