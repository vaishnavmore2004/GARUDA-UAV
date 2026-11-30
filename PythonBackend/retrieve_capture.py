
from pathlib import Path
from database import get_connection

EXPORT_DIR = Path(__file__).resolve().parent / "retrieved_captures"


def retrieve_capture(capture_id):

    connection = get_connection()

    try:
        record = connection.execute(
            """
            SELECT capture_id, captured_image, captured_at
            FROM simulation_captures
            WHERE capture_id = ?
            """,
            (capture_id,)
        ).fetchone()

        if record is None:
            print("Error: Capture ID not found.")
            return

        EXPORT_DIR.mkdir(parents=True, exist_ok=True)

        output_path = EXPORT_DIR / (
            f"Retrieved_Capture_{capture_id}.png"
        )

        output_path.write_bytes(record["captured_image"])

        print("\n===== GARUDA IMAGE RETRIEVAL =====")
        print("Image retrieved successfully.")
        print("Capture ID:", record["capture_id"])
        print("Captured At:", record["captured_at"])
        print("Image Size:", len(record["captured_image"]), "bytes")
        print("Saved Location:", output_path)
        print("==================================")

    except Exception as error:
        print("Retrieval error:", error)

    finally:
        connection.close()


if __name__ == "__main__":

    try:
        capture_id = int(input("Enter Capture ID: "))
        retrieve_capture(capture_id)

    except ValueError:
        print("Please enter a valid numeric Capture ID.")

