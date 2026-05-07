# SmartDentWeb: Processing Dental X-Ray Images with Deep Learning Methods: Tooth Segmentation and Disease Detection

Dental X-ray images play a critical role in the diagnosis and treatment planning of oral and dental health diseases. However, manual analysis of these images is not only time-consuming but also prone to error, which can lead to disruptions in the diagnostic process. This project is a web-based decision support system aimed at performing **tooth segmentation** and **disease detection** by processing dental X-ray images using deep learning-based methods.

This study aims to solve two important tasks simultaneously—tooth segmentation and disease analysis for pediatric and adult individuals—thereby making clinical workflows more efficient, providing a reliable system for dentists, and minimizing diagnostic errors.

## Project Overview

In this study, dental diseases were detected and tooth structures were segmented at the pixel level using Faster R-CNN and U-Net deep learning architectures. To present the system through an easy-to-use web platform, a web interface and backend were developed with ASP.NET Core, and MsSql was used as the database.

By uploading X-ray images to the system, users can:
1. Diagnose diseases on the image (Caries, Pulpitis, Apical Periodontitis, etc.).
2. View the tooth boundaries segmented at the pixel level.

## Technologies and Architecture Used

- **Deep Learning & Image Processing:** Python, PyTorch, Torchvision, OpenCV, Faster R-CNN, U-Net
- **Web Interface:** ASP.NET (MVC)
- **Backend:** ASP.NET Core
- **Database:** MS SQL Server
- **Server:** IIS (Internet Information Services)

## Models and Datasets

Separate deep learning models and datasets were used for two different image processing tasks in the project:

### 1. Disease Detection (Faster R-CNN)
Diseases in dental X-rays are detected using the Faster R-CNN model. The model consists of 5 modules (Feature extraction, Region proposal, Alignment, Classification, and Bounding Box regression) and operates with high accuracy.
- **Dataset:** *Children’s Dental Panoramic Radiographs Dataset*
- It contains a total of 70 pediatric dental images and labels in JSON format (point, label).
- **Transformations:** ToTensor() normalization and RandomHorizontalFlip() data augmentation were used.
- **Classes:** Apical Periodontitis, Deep Fissure, Pulpitis, Tooth Development Anomaly, Caries, Other.

### 2. Tooth Segmentation (U-Net)
Tooth segmentation in panoramic dental X-rays is achieved using the U-Net architecture.
- **Dataset:** *Teeth Segmentation on X-Ray Images*
- It includes 598 adult panoramic X-ray and mask images.
- Images were standardized to a size of 256x256 pixels and processed in RGB format.
- **Training:** Optimized with the CrossEntropyLoss function, the segmentation results are presented as color-coded (masked) outputs. (Although the model was trained with adult images, it also yields successful results on pediatric images).

## Project Structure

```bash
SmartDentWeb/
├── SmartDentWeb/                # ASP.NET Core Web Application
│   ├── Controllers/             # MVC Controller files (Application Logic)
│   ├── Scripts/                 # Deep learning prediction scripts
│   │   ├── predict_dental.py    # Disease detection with Faster R-CNN
│   │   └── segment_dental.py    # Tooth segmentation with U-Net
│   ├── Views/                   # Web interface files
│   ├── Models/                  # Database and data models
│   ├── wwwroot/                 # Static files (CSS, JS, Uploaded Images)
│   └── ...
└── README.md
```

## Setup and Running

### Requirements
- .NET 6.0+ SDK (or the appropriate .NET Core SDK for the project version)
- Python 3.8+ (For running deep learning scripts)
- Required Python libraries: `torch`, `torchvision`, `opencv-python`, `Pillow`, `numpy`
- MS SQL Server (For database connection)

### Steps

1. **Clone the Repository:**
   ```bash
   git clone https://github.com/your_username/SmartDentWeb.git
   cd SmartDentWeb
   ```

2. **Install Python Dependencies:**
   ```bash
   pip install torch torchvision opencv-python Pillow numpy
   ```

3. **Add Deep Learning Models:**
   Make sure to add the trained model weight files (`.pth` extension files) to the corresponding paths in the project (or the `Scripts` folder). (e.g., `fasterrcnn_model.pth`, `unet_model.pth`)

4. **Configure the Database:**
   Update the `ConnectionStrings` section in the `appsettings.json` file according to your local or remote MS SQL server. Then apply the Entity Framework Core migrations:
   ```bash
   cd SmartDentWeb
   dotnet ef database update
   ```

5. **Start the Application:**
   ```bash
   dotnet run
   ```
   You can access the system through your browser using the port where the application is running (e.g., `https://localhost:5001`).

## Usage Scenario
1. The user logs into the web interface and selects a dental X-ray (panoramic) from the **Upload New Image** section.
2. In the background, the system runs the corresponding Python script (`predict_dental.py` or `segment_dental.py`) via ASP.NET.
3. Python scripts process the image by loading the PyTorch models, and then visualize and save the results.
4. The resulting output (processed/segmented image and disease scores) is presented to the user interface quickly and interactively.

## Contributing
This project is open for development. If you would like to contribute, please create a "Pull Request" or report your issues through the "Issues" tab.

## License
This project was developed for educational and research purposes.
