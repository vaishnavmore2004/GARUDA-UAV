
import cv2
import numpy as np
import time


class VisionEngine:

    def __init__(self):

        cascade_path = (
            cv2.data.haarcascades
            + "haarcascade_frontalface_default.xml"
        )

        self.face_detector = cv2.CascadeClassifier(
            cascade_path
        )

        if self.face_detector.empty():
            raise RuntimeError(
                "Face detection model failed to load"
            )

        print("GARUDA Vision Engine initialized")


    def process_image(self, image_bytes):

        start_time = time.perf_counter()

        # Convert image bytes into NumPy array
        image_array = np.frombuffer(
            image_bytes,
            dtype=np.uint8
        )

        # Decode image
        image = cv2.imdecode(
            image_array,
            cv2.IMREAD_COLOR
        )

        if image is None:
            raise ValueError("Invalid image file")

        # Obtain image dimensions
        height, width = image.shape[:2]

        # Convert image to grayscale
        gray = cv2.cvtColor(
            image,
            cv2.COLOR_BGR2GRAY
        )

        # Detect faces
        faces = self.face_detector.detectMultiScale(
            gray,
            scaleFactor=1.1,
            minNeighbors=5,
            minSize=(30, 30)
        )

        detections = []

        for x, y, w, h in faces:

            detections.append({
                "label": "Face",
                "x": int(x),
                "y": int(y),
                "width": int(w),
                "height": int(h)
            })

        processing_time = (
            time.perf_counter() - start_time
        ) * 1000

        return {
            "status": "success",
            "face_count": len(detections),
            "image_width": width,
            "image_height": height,
            "processing_time_ms": round(
                processing_time, 2
            ),
            "detections": detections
        }
