using System.Runtime.ExceptionServices;
using SplashKitSDK;
using static SplashKitSDK.SplashKit;

int userOption;
int musicOption = 0;
Music mymusic = null;
String musicObj = "";

WriteLine("Welcome to my simple music player ");
WriteLine("1: Load song \n2: Play song \n3: Stop song \n4: Quit");
userOption = Convert.ToInt16(ReadLine());
if (userOption < 5)
{
    if (userOption == 1)
    {
        WriteLine("Music on your machine:\n 1. Music1 [1] \n 2. Music2 [2]");
        musicOption = Convert.ToInt16(ReadLine());
        if (musicOption == 1 || musicOption == 2)
        {
            mymusic = LoadMusic(musicObj, $"C:\\University_Folder\\intro to programming\\Task 5\\Code in task\\Music Player\\Resourses\\{musicOption}.mp3");
            WriteLine("Music Loaded Sucefully");
            WriteLine("1: Load song \n2: Play song \n3: Stop song \n4: Quit");
            userOption = Convert.ToInt16(ReadLine());
        }
        else
        {
            WriteLine("Music can't be loaded");
        }

    }
    if (userOption == 2)
    {
        if (musicOption == 1)
        {
            PlayMusic(mymusic);
            WriteLine("1: Load song \n2: Play song \n3: Stop song \n4: Quit");
            userOption = Convert.ToInt16(ReadLine());
        }
        else if (musicOption == 2)
        {
            PlayMusic(mymusic);
            WriteLine("1: Load song \n2: Play song \n3: Stop song \n4: Quit");
            userOption = Convert.ToInt16(ReadLine());
        }
        else
        {
            WriteLine("First choose a music to load.");
            WriteLine("1: Load song \n2: Play song \n3: Stop song \n4: Quit");
            userOption = Convert.ToInt16(ReadLine());
        }
    }
    if (userOption == 3)
    {
        StopMusic();
        Write("music stopped");
        WriteLine("1: Load song \n2: Play song \n3: Stop song \n4: Quit");
        userOption = Convert.ToInt16(ReadLine());

    }
    else
    {
        WriteLine("First choose a music to load.");
        WriteLine("1: Load song \n2: Play song \n3: Stop song \n4: Quit");
        userOption = Convert.ToInt16(ReadLine());
    }
    if (userOption == 4)
    {
        WriteLine("existing music player");
    }
}
else
{
    WriteLine("invalid option");
}
