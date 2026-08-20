using System;
using System.Collections.Generic;
using System.IO;

namespace SymulatorRS232
{
    public static class ObslugaTekstu
    {

        private static bool[] DecymalnyNaBinarny(int dec)
        {
            int decimalValue = dec;
            bool[] binary = new bool[16];

            for (int i = 15; i >= 0; i--)
            {
                binary[i] = (decimalValue % 2 == 1);
                decimalValue /= 2;
            }
            return binary;
        }

        private static int BinarnyNaDecymalny(bool[] bin)
        {
            int decimalValue = 0;
            int n = 1;

            for (int i = bin.Length - 1; i >= 0; i--)
            {
                if (bin[i])
                {
                    decimalValue += n;
                }
                n *= 2;
            }
            return decimalValue;
        }


        private static bool[] OdwrocTablice(bool[] array)
        {
            bool[] reversedArray = new bool[array.Length];

            for (int i = 0; i < array.Length; i++)
            {
                reversedArray[i] = array[array.Length - 1 - i];
            }
            return reversedArray;
        }

        private static bool[] DodajBityStopStart(bool[] byteData)
        {
            bool[] frame = new bool[11];
            frame[0] = false;

            for (int i = 0; i < 8; i++)
            {
                frame[i + 1] = byteData[i];
            }
            frame[9] = true;
            frame[10] = true;
            return frame;
        }

        private static bool[] UsunBityStopStart(bool[] frameData)
        {
            bool[] byteData = new bool[8];

            for (int i = 0; i < 8; i++)
            {
                byteData[i] = frameData[i + 1];
            }
            return byteData;
        }

        private static bool[] ZnakNaSłowoBinarne(char znak)
        {
            int asciiCode = (int)znak;
            bool[] characterByte = OdwrocTablice(DecymalnyNaBinarny(asciiCode));
            return DodajBityStopStart(characterByte);
        }

        public static bool[][] LancuchNaSlowaBinarne(string lancuch)
        {
            bool[][] binaryWords = new bool[lancuch.Length][];

            for (int i = 0; i < lancuch.Length; i++)
            {
                binaryWords[i] = ZnakNaSłowoBinarne(lancuch[i]);
            }
            return binaryWords;
        }


        private static char SłowoBinarneNaZnak(bool[] binaryWord)
        {
            bool[] byteData = UsunBityStopStart(binaryWord);
            int asciiCode = BinarnyNaDecymalny(OdwrocTablice(byteData));
            return (char)asciiCode;
        }


        public static string SlowaBinarneNaLancuch(bool[][] binaryWords)
        {
            string text = "";

            foreach (bool[] elem in binaryWords)
            {
                text += SłowoBinarneNaZnak(elem);
            }
            return text;
        }


        private static string CyfraNaTekst(bool[] digit)
        {
            string text = "";

            for (int i = 0; i < digit.Length; i++)
            {
                text += (digit[i] ? "1" : "0");
            }
            return text;
        }

        public static string CyfraNaTekst(bool[][] digit)
        {
            string text = "";
            int count = 0;

            foreach (bool[] elem in digit)
            {
                text += (CyfraNaTekst(elem) + "  ");
                count++;

                if (count != 0 && count % 4 == 0)
                {
                    text += "\r\n";
                }
            }
            return text;
        }


        public static int ZliczLinie(StreamReader file)
        {
            int linesCount = 0;

            while ((file.ReadLine()) != null)
            {
                linesCount++;
            }
            return linesCount;
        }


        public static string[] ZaladowaniePlikuDoTablicy(StreamReader file, int linesCount)
        {
            string line = "";
            int i = 0;
            string[] array = new string[linesCount];

            while ((line = file.ReadLine()) != null)
            {
                array[i] = line;
                i++;
            }
            return array;
        }


        public static string Cenzura(string textS, string[] profanityList)
        {
            string text = textS;
            string censoredText = "";

            foreach (string word in profanityList)
            {
                string stars = new string('*', word.Length);

                text = text.Replace(word, stars);
                text = text.Replace(word.ToLower(), stars);
                text = text.Replace(word.ToUpper(), stars);
            }
            return text;
        }
    }
}
