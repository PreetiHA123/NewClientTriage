"""
Run this script once to convert the sklearn AdaBoost pickle model to ONNX.
Requires: pip install skl2onnx joblib onnx
"""
import joblib
import numpy as np
from skl2onnx import convert_sklearn
from skl2onnx.common.data_types import FloatTensorType

best_model = joblib.load("best_adaboost_model.pkl")

initial_type = [("float_input", FloatTensorType([None, 26]))]
onnx_model = convert_sklearn(best_model, initial_types=initial_type, target_opset=17)

output_path = "NewClientTriageFunction/Models/best_adaboost_model.onnx"
with open(output_path, "wb") as f:
    f.write(onnx_model.SerializeToString())

print(f"Model saved to {output_path}")

# Print input/output names for reference
import onnx
model = onnx.load(output_path)
print("Inputs:", [i.name for i in model.graph.input])
print("Outputs:", [o.name for o in model.graph.output])
