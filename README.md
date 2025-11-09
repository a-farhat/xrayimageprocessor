
# 🩻 X-Ray Image Processor
### A Python + .NET Core Integration Project

---

## 📖 Overview

**X-Ray Image Processor** is a hybrid **ASP.NET Core MVC + Python** application that analyzes chest X-ray images using **deep learning models** from the **TorchXRayVision** library.

This project demonstrates:
- How to integrate **Python machine learning models** into a **.NET Core web application**
- How to process X-ray images and return AI-based diagnostic insights
- How to handle **Python virtual environments (venv)** and **Torch model setup** reliably on Windows

---

## 🧠 Core Features
✅ Upload a chest X-ray image via the ASP.NET web interface  
✅ Send the image to a Python analysis script (`analyze_xray.py`)  
✅ Predict medical findings using **TorchXRayVision** pretrained models  
✅ Display the top 5 most likely conditions with confidence scores  
✅ Debug environment setup directly from the `.cshtml` page  

---

## 🧩 Architecture

| Layer | Technology | Description |
|-------|-------------|-------------|
| Web UI | ASP.NET Core MVC (.NET 6 or higher) | Handles user upload & display |
| Backend Bridge | C# `ProcessStartInfo` | Runs Python scripts from C# |
| AI Engine | Python 3.10 + Torch + TorchXRayVision | Performs the X-ray image analysis |
| Environment | Virtual Environment (`venv`) | Isolated dependency setup for Python |

---

## ⚙️ Setup Instructions (Windows)

### 1️⃣ Create and Activate Virtual Environment
```powershell
py -3.10 -m venv C:\venv
C:\venv\Scripts\Activate.ps1
```

### 2️⃣ Install Required Python Libraries
```powershell
pip install torch torchvision torchxrayvision numpy imageio pandas scikit-image tqdm requests
```

Confirm the installation:
```powershell
python -m pip show torchxrayvision
```

---

### 3️⃣ Test TorchXRayVision
Run a quick check inside your virtual environment:
```powershell
python -c "import torchxrayvision; print('TorchXRayVision OK ✅')"
```

If it prints without error → you’re ready to go.

---

### 4️⃣ Configure ASP.NET to Use This Environment
In your controller or service that runs the Python scripts, ensure the path points to:
```
C:\venv\Scripts\python.exe
```

Example C# usage:
```csharp
process.StartInfo.FileName = @"C:\venv\Scripts\python.exe";
process.StartInfo.Arguments = $"python\\analyze_xray.py \"{imagePath}\"";
```

---

## 🧪 Test the X-Ray Analyzer

You can run the analyzer manually to test it before connecting it to .NET:
```powershell
python python\analyze_xray.py "C:\path\to\sample_xray.jpg"
```

Expected output (JSON):
```json
{
  "status": "success",
  "image": "C:\\path\\to\\sample_xray.jpg",
  "top_predictions": {
    "Infiltration": 0.72,
    "Pneumonia": 0.56,
    "Effusion": 0.42,
    "Atelectasis": 0.31,
    "Mass": 0.18
  }
}
```

---

## 📂 Project Structure

```
X-RayImageProcessor/
│
├── Controllers/
│   ├── XRayController.cs
│
├── Views/
│   ├── XRay/
│       ├── Index.cshtml
│       ├── Result.cshtml
│
├── python/
│   ├── analyze_xray.py        # Python model & image processing logic
│
├── wwwroot/
│   ├── uploads/               # Uploaded X-ray images
│
├── appsettings.json
├── README.md
└── X-RayImageProcessor.csproj
```

---

## ⚠️ Important Notes

- **TorchXRayVision weights** will automatically download on first use.  
  If you see a “file corrupted” or “EOF” message, delete the model file under:
  ```
  C:\Users\<YourUser>\.torchxrayvision\models_data\
  ```
  and re-run the analyzer — it will redownload.

- Avoid using emojis or non-ASCII characters in `print()` if running via PowerShell (it can cause encoding errors).

---

## 🧰 Dependencies

| Library | Purpose |
|----------|----------|
| torch | Deep learning framework |
| torchvision | Image transformations |
| torchxrayvision | Pretrained X-ray models & datasets |
| imageio | Image file loading |
| numpy | Array & numerical operations |
| pandas | Data formatting |
| scikit-image | Image preprocessing |
| tqdm | Progress tracking |
| requests | Download model weights |

---

Integration of AI models into .NET web frameworks.  
Focus: Health Data Science, Computer Vision, and Intelligent Web Applications.
