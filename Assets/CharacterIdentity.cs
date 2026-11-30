
using UnityEngine;

public class CharacterIdentity : MonoBehaviour
{
    [Header("Avatar Identity")]

    public string avatarID = "AVT-001";

    public string characterName = "Narendra Modi";

    public string dateOfBirth = "1950-09-17";


    [Header("Registration Information")]

    public string category = "Human Avatar";

    public string registrationStatus = "Registered";

    public bool isRegistered = true;


    [Header("Additional Information")]

    [TextArea(3, 5)]
    public string description =
        "Registered virtual character in GARUDA UAV simulation.";


    public string GetIdentityInformation()
    {
        return
            "Avatar ID: " + avatarID + "\n" +
            "Name: " + characterName + "\n" +
            "DOB: " + dateOfBirth + "\n" +
            "Category: " + category + "\n" +
            "Status: " + registrationStatus + "\n" +
            "Source: Unity Avatar Metadata";
    }
}
