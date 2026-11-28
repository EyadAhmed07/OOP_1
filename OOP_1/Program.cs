using OOP_1.Struct;
using System.Security.Cryptography;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace OOP_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question01
            /*
              a) No thing will happen bec, struct is copied by value
              b) variable will changed bec, class is a reference type           
            */
            #endregion


            #region Question02
            //a)  1.No validation for values  2.Any outside can read or overwrite  3.leads to bugs
            //b) It prevent invalid data and controls how fields are read or change
            #endregion



            //Create one DeliveryAddress value, copy it into a second variable
            DeliveryAddress originalAdd = new DeliveryAddress(15, "tahrir street ", "Cairo");
            DeliveryAddress Address02 = originalAdd;
            Address02.City = "cairo";
            Address02.BuildingNumber = 20;
            Address02.Street = "Makram Ebied";

            
            DeliveryCenter deliveryCenter = new DeliveryCenter();

            #region point b,c
            for (int i = 0 ; i < 3 ; i++)
            {
                Console.WriteLine($"\t***Enter Shipment {i + 1} Data***");

                string trackingcode;
                while (true)
                {
                    Console.Write("Tracking Code: ");
                    trackingcode = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(trackingcode))
                        break;
                    else
                        Console.WriteLine("Invalid Track Code");

                }

                string Description;
                while (true)
                {
                    Console.Write("Description: ");
                    Description = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(Description))
                        break;
                    else
                        Console.WriteLine("Invalid Description ");

                }

                double Weight;
                while (true)
                {
                    Console.Write("Weight: ");
                    if (double.TryParse(Console.ReadLine(), out Weight) && Weight > 0)
                        break;
                    else
                        Console.WriteLine("Invalid Weight");
                }

                decimal DeliveryFee;
                while (true)
                {
                    Console.Write("Delivery Fee: ");
                    if (decimal.TryParse(Console.ReadLine(), out DeliveryFee) && DeliveryFee > 0)
                        break;
                    else
                        Console.WriteLine("Invalid DeliveryFee");
                }

                string city;
                while (true)
                {
                    Console.Write("City: ");
                    city = Console.ReadLine()!;
                    if (!string.IsNullOrWhiteSpace(city))
                        break;
                    else
                        Console.WriteLine("Invalid City");
                }

                string street;
                while (true)
                {
                    Console.Write("Street: ");
                    street = Console.ReadLine()!;
                    if (!string.IsNullOrWhiteSpace(street))
                        break;
                    else
                        Console.WriteLine("Invalid Street");
                }

                int buildNum;
                while (true)
                {
                    Console.Write("Building Number:");
                    bool num = int.TryParse(Console.ReadLine(), out buildNum);
                    if (num)
                        break;
                    else
                        Console.WriteLine("Invalid Building Number");
                }


                DeliveryAddress deliveryAddress = new DeliveryAddress(buildNum, street, city);
                Shipment shipment = new Shipment(trackingcode, Description, Weight, DeliveryFee, deliveryAddress);
               
                //Add shipment  to the DeliveryCenter.
                if (deliveryCenter.AddShipment(shipment))
                    Console.WriteLine("#Shipment added successfully.\n");
                else
                    Console.WriteLine("Not Available now");
            }
            #endregion


            #region Display Shipments
            Console.WriteLine("\n\t -----All Shipments-----\n");
            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"******Shipment{i + 1}********\n");
                deliveryCenter[i].PrintShipment();
                Console.WriteLine("=========================");
            }
            #endregion


            #region point e,f,g
            Console.Write("\nEnter Tracking code to search: ");
            string trackCode = Console.ReadLine()!;
            Shipment foundship = deliveryCenter[trackCode];
            if (foundship.TrackingCode != null)
            {
                Console.WriteLine("\t***Shipment found***");
                foundship.PrintShipment();
            }
            else
            {
                Console.WriteLine("\t***Shipment not found***");
            } 
            #endregion


            #region Struct Copy behaviour
            Console.WriteLine("\n----Struct copy test-----");
            Console.WriteLine($"original Address:{originalAdd.GetFullAddress()}");
            Console.WriteLine($"Address:{Address02.GetFullAddress()}\n"); 
            #endregion


        }
    }
}
