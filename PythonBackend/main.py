
from fastapi import FastAPI, UploadFile, File
from fastapi import HTTPException

import cv2
import numpy as np

from datetime import datetime
from vision_engine import VisionEngine


app = FastAPI(
    title="GARUDA AI Backend",
    description="Unity UAV Computer Vision Simulation",
    version="2.0.0"
)

vision = VisionEngine()


@app.get("/")
def home():

    return {
        "project": "GARUDA AI",
        "status": "ONLINE",
        "backend": "Python FastAPI",
        "opencv_version": cv2.__version__,
        "vision_engine": "ACTIVE"
    }


@app.get("/health")
def health_check():

    return {
        "status": "healthy",
        "opencv": cv2.__version__,
        "numpy": np.__version__,
        "timestamp": datetime.now().isoformat()
    }


@app.get("/system")
def system_information():

    return {
        "project": "GARUDA",
        "version": "2.0.0",
        "environment": "Unity 3D",
        "camera": "Virtual UAV Camera",
        "processing_engine": "OpenCV",
        "face_detection": "ACTIVE",
        "identity_mode": "Simulated avatar identity"
    }


@app.post("/detect")
async def detect_faces(
    file: UploadFile = File(...)
):

    image_bytes = await file.read(
        5 * 1024 * 1024 + 1
    )

    if len(image_bytes) > 5 * 1024 * 1024:
        raise HTTPException(
            status_code=413,
            detail="Image exceeds 5 MB limit"
        )

    try:

        result = vision.process_image(
            image_bytes
        )

        return result

    except ValueError as error:

        raise HTTPException(
            status_code=400,
            detail=str(error)
        )
