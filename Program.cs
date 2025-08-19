using System;

namespace OOPSandboxV2
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // Uncomment to test, im to lazy to make the menu xD
            ThemPDFTasks.RunAll(); // Start på klasseprogrammering.pdf
            Figure.RunTest(); // Figur opgave.JPG
            PersonV2.Test(); // Opgave med brug af Constructor og static
            Box.Test(); // Opgave med operator overload m.m.
            Beer.Test(); // Beer Klasse <-- Er begyndt at blive doven her fra... = ChatGPT
            ZooDemo.Run(); // Zoo Management System <-- Yup I'm still lazy...
        }
    }
}
