
using UnityEngine;
using TMPro;

public class AvatarInformationDisplay : MonoBehaviour
{
    [Header("References")]
    public CharacterIdentity selectedAvatar;
    public TMP_Text avatarInfoText;

    [Header("Display Status")]
    public bool informationDisplayed = false;
    public string currentAvatarID;
    public string currentAvatarName;

    void Start()
    {
        ResetDisplay();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.I))
        {
            DisplayAvatarInformation();
        }

        if (Input.GetKeyDown(KeyCode.K))
        {
            ResetDisplay();
        }
    }

    public void DisplayAvatarInformation()
    {
        if (avatarInfoText == null)
        {
            Debug.LogWarning(
                "Avatar information text not assigned."
            );
            return;
        }

        if (selectedAvatar == null)
        {
            avatarInfoText.text =
                "GARUDA | AVATAR DATABASE\n\n" +
                "NO AVATAR SELECTED";
            return;
        }

        if (!selectedAvatar.isRegistered)
        {
            avatarInfoText.text =
                "GARUDA | AVATAR DATABASE\n\n" +
                "STATUS: UNREGISTERED AVATAR";
            return;
        }

        currentAvatarID = selectedAvatar.avatarID;
        currentAvatarName = selectedAvatar.characterName;

        informationDisplayed = true;

        avatarInfoText.text =
            "GARUDA | AVATAR DATABASE\n\n" +
            selectedAvatar.GetIdentityInformation() +
            "\n\nMODE: SIMULATION";

        Debug.Log(
            "GARUDA: Avatar profile loaded - " +
            currentAvatarID
        );
    }

    public void ResetDisplay()
    {
        informationDisplayed = false;
        currentAvatarID = "";
        currentAvatarName = "";

        if (avatarInfoText != null)
        {
            avatarInfoText.text =
                "GARUDA | AVATAR DATABASE\n\n" +
                "NO AVATAR SELECTED\n\n" +
                "STATUS: STANDBY\n" +
                "PRESS I TO LOAD PROFILE";
        }
    }
}
