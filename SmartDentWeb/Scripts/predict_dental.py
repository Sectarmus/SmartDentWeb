import json
import torch
import torchvision.transforms as T
from PIL import Image, ImageDraw, ImageFont
from torchvision.models.detection import fasterrcnn_resnet50_fpn
import os
import sys

# Label map (Çince -> Türkçe)
label_map = {
    1: "Diğer",
    2: "Apikal Periodontit",
    3: "Derin Fissür",
    4: "Pulpitis",
    5: "Diş Gelişim Anomalisi",
    6: "Çürük"
}

# Sınıf renkleri
label_colors = {
    1: "gray",
    2: "red",
    3: "blue",
    4: "orange",
    5: "purple",
    6: "green"
}

def load_model(model_path, num_classes=7):
    model = fasterrcnn_resnet50_fpn(num_classes=num_classes)
    model.load_state_dict(torch.load(model_path, map_location="cpu"))
    model.eval()
    return model

def predict_single_image(model_path, image_path, output_path):
    try:
        model = load_model(model_path)

        image = Image.open(image_path).convert("RGB")
        transform = T.Compose([
            T.ToTensor()
        ])
        image_tensor = transform(image).unsqueeze(0)

        with torch.no_grad():
            prediction = model(image_tensor)[0]

        draw = ImageDraw.Draw(image)

        try:
            font = ImageFont.truetype("arial.ttf", size=20)
        except:
            font = ImageFont.load_default()

        # Tahmin sonuçlarını saklamak için bir liste
        results = []

        for box, label, score in zip(prediction["boxes"], prediction["labels"], prediction["scores"]):
            if score < 0.5:
                continue

            box = box.tolist()
            label_id = int(label.item())
            label_name = label_map.get(label_id, str(label_id))
            color = label_colors.get(label_id, "white")
            score_value = float(score.item())

            draw.rectangle(box, outline=color, width=3)
            text = f"{label_name}: {score_value:.2f}"
            draw.text((box[0], box[1] - 10), text, fill=color, font=font)

            # Tahmin sonucunu listeye ekle
            results.append({
                "label": label_name,
                "score": score_value,
                "box": box
            })

        # Görseli kaydet
        os.makedirs(os.path.dirname(output_path), exist_ok=True)
        image.save(output_path)

        # Sonuçları JSON formatında döndür
        output = {
            "status": "success",
            "predictions": results,
            "output_image_path": output_path
        }
        print(json.dumps(output))
    except Exception as e:
        # Hata durumunda JSON formatında hata mesajı döndür
        output = {
            "status": "error",
            "message": str(e)
        }
        print(json.dumps(output))
        sys.exit(1)

if __name__ == "__main__":
    if len(sys.argv) != 4:
        print(json.dumps({"status": "error", "message": "Lütfen model yolu, giriş görüntüsü yolu ve çıkış görüntüsü yolunu sağlayın."}))
        sys.exit(1)

    model_path = sys.argv[1]
    image_path = sys.argv[2]
    output_path = sys.argv[3]

    predict_single_image(model_path, image_path, output_path)