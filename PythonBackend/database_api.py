
import sqlite3
from datetime import date
from contextlib import closing

from fastapi import (
    APIRouter,
    HTTPException,
    UploadFile,
    File,
    Form
)

from fastapi.responses import Response
from database import get_connection


# ==========================================
# GARUDA DATABASE ROUTER
# ==========================================

router = APIRouter(
    prefix="/database",
    tags=["GARUDA Database"]
)

MAX_IMAGE_SIZE = 10 * 1024 * 1024


# ==========================================
# 1. DATABASE STATUS
# ==========================================

@router.get("/status")
def database_status():

    with closing(get_connection()) as connection:

        avatar_count = connection.execute(
            "SELECT COUNT(*) FROM avatar_profiles"
        ).fetchone()[0]

        capture_count = connection.execute(
            "SELECT COUNT(*) FROM simulation_captures"
        ).fetchone()[0]

        return {
            "status": "connected",
            "database": "SQLite",
            "registered_avatars": avatar_count,
            "stored_captures": capture_count
        }


# ==========================================
# 2. RETRIEVE ALL AVATAR PROFILES
# ==========================================

@router.get("/avatars")
def get_avatars():

    with closing(get_connection()) as connection:

        records = connection.execute(
            """
            SELECT *
            FROM avatar_profiles
            ORDER BY person_id
            """
        ).fetchall()

        return {
            "total_avatars": len(records),
            "avatars": [dict(row) for row in records]
        }


# ==========================================
# 3. RETRIEVE INDIVIDUAL AVATAR PROFILE
# ==========================================

@router.get("/avatars/{person_id}")
def get_avatar(person_id: str):

    with closing(get_connection()) as connection:

        record = connection.execute(
            """
            SELECT *
            FROM avatar_profiles
            WHERE person_id = ?
            """,
            (person_id,)
        ).fetchone()

        if record is None:
            raise HTTPException(
                status_code=404,
                detail="Avatar not found"
            )

        return dict(record)


# ==========================================
# 4. RETRIEVE ALL CAPTURE RECORDS
# ==========================================

@router.get("/captures")
def get_captures():

    with closing(get_connection()) as connection:

        records = connection.execute(
            """
            SELECT
                c.capture_id,
                c.person_id,
                a.name,
                a.date_of_birth,
                c.image_format,
                c.captured_at,
                LENGTH(c.captured_image)
                    AS image_size_bytes
            FROM simulation_captures c
            JOIN avatar_profiles a
                ON c.person_id = a.person_id
            ORDER BY c.capture_id DESC
            """
        ).fetchall()

        return {
            "total_captures": len(records),
            "captures": [dict(row) for row in records]
        }


# ==========================================
# 5. RETRIEVE STORED PNG IMAGE
# ==========================================

@router.get("/captures/{capture_id}/image")
def get_capture_image(capture_id: int):

    with closing(get_connection()) as connection:

        record = connection.execute(
            """
            SELECT captured_image
            FROM simulation_captures
            WHERE capture_id = ?
            """,
            (capture_id,)
        ).fetchone()

        if record is None:
            raise HTTPException(
                status_code=404,
                detail="Capture not found"
            )

        return Response(
            content=record["captured_image"],
            media_type="image/png"
        )


# ==========================================
# 6. REGISTER VIRTUAL AVATAR CAPTURE
# ==========================================

@router.post("/captures", status_code=201)
def register_capture(

    person_id: str = Form(...),

    name: str = Form(...),

    date_of_birth: date = Form(...),

    file: UploadFile = File(...)

):

    try:

        # ----------------------------------
        # VALIDATE FICTIONAL AVATAR METADATA
        # ----------------------------------

        person_id = person_id.strip()
        name = name.strip()

        if (
            not person_id.startswith("AVT-")
            or len(person_id) > 50
            or len(person_id) <= 4
        ):

            raise HTTPException(
                status_code=400,
                detail="Invalid virtual avatar ID"
            )

        if not name or len(name) > 150:

            raise HTTPException(
                status_code=400,
                detail="Invalid fictional avatar name"
            )

        if date_of_birth > date.today():

            raise HTTPException(
                status_code=400,
                detail="Invalid date of birth"
            )


        # ----------------------------------
        # READ AND VALIDATE PNG IMAGE
        # ----------------------------------

        image_data = file.file.read(
            MAX_IMAGE_SIZE + 1
        )

        if not image_data:

            raise HTTPException(
                status_code=400,
                detail="Empty image"
            )

        if len(image_data) > MAX_IMAGE_SIZE:

            raise HTTPException(
                status_code=413,
                detail="Image exceeds 10 MB"
            )

        if not image_data.startswith(
            b"\x89PNG\r\n\x1a\n"
        ):

            raise HTTPException(
                status_code=400,
                detail="Only PNG images are supported"
            )


        # ----------------------------------
        # CONNECT TO SQLITE DATABASE
        # ----------------------------------

        with closing(get_connection()) as connection:

            with connection:

                # --------------------------
                # REGISTER AVATAR PROFILE
                # --------------------------

                connection.execute(
                    """
                    INSERT OR IGNORE INTO avatar_profiles
                    (
                        person_id,
                        name,
                        date_of_birth
                    )
                    VALUES (?, ?, ?)
                    """,
                    (
                        person_id,
                        name,
                        date_of_birth.isoformat()
                    )
                )


                # --------------------------
                # VERIFY AVATAR PROFILE
                # --------------------------

                profile = connection.execute(
                    """
                    SELECT *
                    FROM avatar_profiles
                    WHERE person_id = ?
                    """,
                    (person_id,)
                ).fetchone()

                if profile is None:

                    raise HTTPException(
                        status_code=500,
                        detail="Profile registration failed"
                    )

                if (
                    profile["name"] != name
                    or profile["date_of_birth"]
                    != date_of_birth.isoformat()
                ):

                    raise HTTPException(
                        status_code=409,
                        detail="Avatar profile details do not match"
                    )


                # --------------------------
                # STORE ACTUAL IMAGE AS BLOB
                # --------------------------

                cursor = connection.execute(
                    """
                    INSERT INTO simulation_captures
                    (
                        person_id,
                        captured_image,
                        image_format
                    )
                    VALUES (?, ?, ?)
                    """,
                    (
                        person_id,
                        image_data,
                        "PNG"
                    )
                )

                capture_id = cursor.lastrowid


                # --------------------------
                # RETRIEVE SAVED TIMESTAMP
                # --------------------------

                capture = connection.execute(
                    """
                    SELECT captured_at
                    FROM simulation_captures
                    WHERE capture_id = ?
                    """,
                    (capture_id,)
                ).fetchone()


            # ------------------------------
            # RETURN SUCCESS RESPONSE
            # ------------------------------

            return {
                "status": "success",
                "message": "Simulation capture saved",
                "capture_id": capture_id,
                "person_id": person_id,
                "name": profile["name"],
                "date_of_birth": profile["date_of_birth"],
                "captured_at": capture["captured_at"],
                "image_size_bytes": len(image_data),
                "image_format": "PNG",
                "storage": "BLOB",
                "identity_source": "Unity avatar metadata"
            }


    except sqlite3.Error as error:

        print("GARUDA DATABASE ERROR:", error)

        raise HTTPException(
            status_code=503,
            detail="Database operation failed"
        )


    finally:

        file.file.close()
