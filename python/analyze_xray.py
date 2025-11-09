import os
import sys
import torch
import torchxrayvision as xrv
import numpy as np
import imageio.v3 as iio
import json

# --- Configuration ---
if len(sys.argv) < 2:
    print(json.dumps({"error": "No image path provided."}))
    sys.exit(1)

image_path = sys.argv[1]

# --- Step 1: Check image file ---
if not os.path.exists(image_path):
    print(json.dumps({"error": f"File not found: {image_path}"}))
    sys.exit(1)

# --- Step 2: Load and preprocess image ---
try:
    img = iio.imread(image_path)
    if len(img.shape) > 2:  # convert RGB → grayscale if needed
        img = np.mean(img, axis=2)
    img = xrv.datasets.normalize(img, 255)  # normalize 0–1
    img = torch.from_numpy(img).unsqueeze(0).unsqueeze(0)  # shape (1, 1, H, W)
except Exception as e:
    print(json.dumps({"error": f"Error loading image: {e}"}))
    sys.exit(1)

# --- Step 3: Load pretrained model ---
try:
    model = xrv.models.DenseNet(weights="all")
    model.eval()
except Exception as e:
    print(json.dumps({"error": f"Model load failed: {e}"}))
    sys.exit(1)

# --- Step 4: Run prediction ---
try:
    with torch.no_grad():
        preds = model(img)
    preds = preds[0].numpy()
except Exception as e:
    print(json.dumps({"error": f"Prediction failed: {e}"}))
    sys.exit(1)

# --- Step 5: Format top results ---
labels = model.pathologies
top_indices = np.argsort(preds)[::-1][:5]
results = {labels[i]: float(preds[i]) for i in top_indices}

# --- Step 6: Output JSON ---
print(json.dumps({
    "status": "success",
    "image": image_path,
    "top_predictions": results
}))
