string agency = Console.ReadLine();
int adultTickets = int.Parse(Console.ReadLine());
int childrenTickets = int.Parse(Console.ReadLine());
double netPricePerAdultTicket = double.Parse(Console.ReadLine());
double priceOfServiceCharge = double.Parse(Console.ReadLine());

if (adultTickets < 1 || adultTickets > 400)
{
    Console.WriteLine("Invalid number of tickets for adults.");
    return;
}
/*
if (childrenTickets < 25 || childrenTickets > 120) 
{
    Console.WriteLine("Invalid number of tickets for children.");
}
*/

if (netPricePerAdultTicket < 100.00 || netPricePerAdultTicket > 1600.00)
{
    Console.WriteLine("Invalid net price per adult ticket.");
    return;
}

if (priceOfServiceCharge < 10.00 || priceOfServiceCharge > 50.00)
{
    Console.WriteLine("Invalid price of service charge.");
    return;
}

double netPricePerChildren = netPricePerAdultTicket - netPricePerAdultTicket * 0.7;
double ticketPriceForAnAdultWithServiceCharge = netPricePerAdultTicket + priceOfServiceCharge;
double ticketPriceForAChildrenWithServiceCharge = netPricePerChildren + priceOfServiceCharge;
double sumPriceOfAllTickets = (childrenTickets * ticketPriceForAChildrenWithServiceCharge) + (adultTickets * ticketPriceForAnAdultWithServiceCharge);
double profit = sumPriceOfAllTickets * 0.2;

Console.WriteLine($"The profit of your agency from {agency} is {profit:F2} lv.");