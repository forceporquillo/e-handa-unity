[System.Serializable]
public class PlayerProfile
{
    public string username;
    public int age;
    public string gender;

    public PlayerProfile(string username, int age, string gender)
    {
        this.username = username;
        this.age = age;
        this.gender = gender;
    }
}