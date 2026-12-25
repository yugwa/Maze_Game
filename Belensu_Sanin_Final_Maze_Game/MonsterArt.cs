namespace Belensu_Sanin_Final_Maze_Game;

/// <summary>
/// ASCII pictures shown when a monster ambushes the player.
/// Raw string literals (""""...."""") keep the backslashes and quotes of the art unchanged.
/// </summary>
public static class MonsterArt
{
    // ASCII art found online, artist signature "snd" is kept inside the picture
    public const string Goblin = """"
                      _____
                  .-,;='';_),-.
                   \_\(),()/_/
                     (,___,)
                    ,-/`~`\-,___
                   / /).:.('--._)
                  {_[ (_,_)
                      | Y |
              snd    /  |  \
                     """ """
        """";

    public const string Slime = """"
                        ________
                    _.-'        '-._
                  .'   o            '.
                 /         _    _     \
                |    .    (o)  (o)  .  |
                |                      |
               /      o    \____/       \
              (                      o   )
               '-.__.-'-.___.-''-.__.-'-'
                    o        .     o
        """";

    // ASCII art found online (artist unknown)
    public const string Golem = """"
                                                     ,--,  ,.-.
                       ,                   \,       '-,-`,'-.' | ._
                      /|           \    ,   |\         }  )/  / `-,',
                      [ ,          |\  /|   | |        /  \|  |/`  ,`
                      | |       ,.`  `,` `, | |  _,...(   (      .',
                      \  \  __ ,-` `  ,  , `/ |,'      Y     (   /_L\
                       \  \_\,``,   ` , ,  /  |         )         _,/
                        \  '  `  ,_ _`_,-,<._.<        /         /
                         ', `>.,`  `  `   ,., |_      |         /
                           \/`  `,   `   ,`  | /__,.-`    _,   `\
                       -,-..\  _  \  `  /  ,  / `._) _,-\`       \
                        \_,,.) /\    ` /  / ) (-,, ``    ,        |
                       ,` )  | \_\       '-`  |  `(               \
                      /  /```(   , --, ,' \   |`<`    ,            |
                     /  /_,--`\   <\  V /> ,` )<_/)  | \      _____)
               ,-, ,`   `   (_,\ \    |   /) / __/  /   `----`
              (-, \           ) \ ('_.-._)/ /,`    /
              | /  `          `/ \\ V   V, /`     /
           ,--\(        ,     <_/`\\     ||      /
          (   ,``-     \/|         \-A.A-`|     /
         ,>,_ )_,..(    )\          -,,_-`  _--`
        (_ \|`   _,/_  /  \_            ,--`
         \( `   <.,../`     `-.._   _,-`
        """";
}
