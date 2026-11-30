
from fastapi import FastAPI, UploadFile, File, HTTPException
from datetime import datetime
import cv2
import numpy as np
import sqlite3

from vision_engine import VisionEngine
from database import initialize_database
from database_api import router as database_router


# ==========================================
# GARUDA UAV BACKEND INITIALIZATION
# ==========================================

app = FastAPI(
    title="GARUDA UAV Backend",
    description="UAV Simulation, Computer Vision and Database Management",
    version="3.0.0"
)


# ==========================================
# INITIALIZE VISION ENGINE
# ==========================================

vision = VisionEngine()


# ==========================================
# INITIALIZE SQLITE DATABASE
# ==========================================

initialize_database()


# ==========================================
# REGISTER DATABASE API ROUTER
# ==========================================

app.include_router(database_router)


# ==========================================
# ROOT ENDPOINT
# ==========================================

@app.get("/")
def root():

    return {
        "project": "GARUDA UAV",
        "version": "3.0.0",
        "status": "online",
        "message": "GARUDA Backend is operational",
        "modules": {
            "computer_vision": "enabled",
            "database": "enabled",
            "snapshot_storage": "enabled",
            "snapshot_retrieval": "enabled"
        }
    }


# ==========================================
# HEALTH CHECK ENDPOINT
# ==========================================

@app.get("/health")
def health():

    return {
        "status": "healthy",
        "service": "GARUDA Backend",
        "timestamp": datetime.now().isoformat()
    }


# ==========================================
# SYSTEM INFORMATION ENDPOINT
# ==========================================

@app.get("/system")
def system_information():

    return {
        "project": "GARUDA UAV",
        "backend_version": "3.0.0",
        "backend_framework": "FastAPI",
        "opencv_version": cv2.__version__,
        "numpy_version": np.__version__,
        "database_engine": "SQLite",
        "sqlite_version": sqlite3.sqlite_version,
        "image_storage": "BLOB",
        "status": "operational"
    }


# ==========================================
# COMPUTER VISION DETECTION ENDPOINT
# ==========================================

@app.post("/detect")
async def detect(file: UploadFile = File(...)):

    MAX_FILE_SIZE = 5 * 1024 * 1024

    try:

        image_bytes = await file.read(MAX_FILE_SIZE + 1)

        if not image_bytes:

            raise HTTPException(
                status_code=400,
                detail="Empty image file"
            )

        if len(image_bytes) > MAX_FILE_SIZE:

            raise HTTPException(
                status_code=413,
                detail="Image exceeds the maximum size of 5 MB"
            )

        result = vision.process_image(image_bytes)

        return result

    except HTTPException:
        raise

    except ValueError as error:

        raise HTTPException(
            status_code=400,
            detail=str(error)
        )

    except Exception:

        raise HTTPException(
            status_code=500,
            detail="Image processing failed"
        )

    finally:

        await file.close()
