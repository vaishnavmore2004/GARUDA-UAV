
from pathlib import Path
from database import get_connection

MAX_IMAGE_SIZE = 10 * 1024 * 1024


def store_capture(person_id, image_path):

    path = Path(image_path)

    if not path.is_file():
        print("Error: Image file not found.")
        return

    if path.stat().st_size > MAX_IMAGE_SIZE:
        print("Error: Image exceeds 10 MB.")
        return

    image_data = path.read_bytes()

    if not image_data.startswith(b"\x89PNG\r\n\x1a\n"):
        print("Error: Please select a PNG image.")
        return

    connection = get_connection()

    try:
        cursor = connection.cursor()

        cursor.execute(
            """
            SELECT person_id, name
            FROM avatar_profiles
            WHERE person_id = ?
            """,
            (person_id,)
        )

        avatar = cursor.fetchone()

        if avatar is None:
            print("Error: Avatar ID does not exist.")
            return

        cursor.execute(
            """
            INSERT INTO simulation_captures
            (person_id, captured_image, image_format)
            VALUES (?, ?, ?)
            """,
            (person_id, image_data, "PNG")
        )

        connection.commit()

        print("\n===== GARUDA DATABASE =====")
        print("Snapshot stored successfully.")
        print("Capture ID:", cursor.lastrowid)
        print("Avatar ID:", avatar["person_id"])
        print("Avatar Name:", avatar["name"])
        print("Image Size:", len(image_data), "bytes")
        print("Storage Format: BLOB")
        print("===========================")

    except Exception as error:
        connection.rollback()
        print("Database error:", error)

    finally:
        connection.close()


if __name__ == "__main__":

    print("GARUDA Simulation Capture Registration")

    person_id = input(
        "Enter fictional avatar ID: "
    ).strip()

    image_path = input(
        "Enter captured PNG image path: "
    ).strip().strip('"')

    store_capture(person_id, image_path)
