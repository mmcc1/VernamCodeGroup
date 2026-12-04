using LibCodeGroup;
using LibVernam;
using System;
using System.Text;

namespace VernamCodeGroup
{
    class Program
    {
        static void Main(string[] args)
        {
            string textToBeEncrypted = "This is a string of text.";
            Console.WriteLine("Text to be encrypted: " + textToBeEncrypted);

            byte[] bytesToBeEncrypted = Encoding.ASCII.GetBytes(textToBeEncrypted);
            Console.WriteLine(Environment.NewLine);
            Console.WriteLine("In Bytes: " + Convert.ToHexString(bytesToBeEncrypted));
            byte[] key = Helpers.GenerateRandomBytes(bytesToBeEncrypted.Length);
            Console.WriteLine(Environment.NewLine);
            Console.WriteLine("Key: " + Convert.ToHexString(key));
            byte[] cipherText = Vernam.Encrypt(bytesToBeEncrypted, key);  //Encrypt
            Console.WriteLine(Environment.NewLine);
            Console.WriteLine("Cipher Text: " + Convert.ToHexString(cipherText));
            string[] lookup = CodeGroup5.GenerateLookup();  //Create a random lookup table for the encoder


            Console.WriteLine(Environment.NewLine);
            Console.WriteLine(Environment.NewLine);

            string codedCipherText = CodeGroup5.ConvertToCode(cipherText); //Encode
            Console.WriteLine(Environment.NewLine);
            Console.WriteLine("Encoded For Transmission: " + codedCipherText);
            byte[] decodedCipherText = CodeGroup5.ConvertFromCode(codedCipherText);  //Decode
            Console.WriteLine(Environment.NewLine);
            Console.WriteLine("Decoded From Transmission: " + Convert.ToHexString(decodedCipherText));

            byte[] decipheredText = Vernam.Decrypt(decodedCipherText, key); //Decrypt
            Console.WriteLine(Environment.NewLine);
            Console.WriteLine("Decrypted Bytes: " + Convert.ToHexString(bytesToBeEncrypted));
            string textThatWasEncrypted = Encoding.ASCII.GetString(decipheredText);
            Console.WriteLine("Decrypted Text: " + textThatWasEncrypted);

            Console.ReadLine();
        }
    }
}
