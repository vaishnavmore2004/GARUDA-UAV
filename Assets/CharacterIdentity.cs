
using UnityEngine;

public class CharacterIdentity : MonoBehaviour
{
    [Header("Avatar Information")]

    public string avatarID = "AVT-001";

    public string characterName = "Virtual Character";

    public string category = "Human Avatar";

    public string registrationStatus = "Registered";

    [TextArea(3, 6)]
    public string description =
        "Registered character in GARUDA simulation.";

    [Header("Simulation Information")]

    public bool isRegistered = true;

    public string GetIdentityInformation()
    {
        return
            "AVATAR ID: " + avatarID + "\n" +
            "NAME: " + characterName + "\n" +
            "CATEGORY: " + category + "\n" +
            "STATUS: " + registrationStatus + "\n" +
            "SOURCE: UNITY METADATA";
    }
}
