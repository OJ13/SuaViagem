using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Booking.Domain.Models;

public class Booking
{
    public Guid Id { get; }
    public string NomePassageiro { get; }
    public DateTime CheckInData { get; set;}
    public DateTime? CheckOutData { get; set; }
    public decimal TotalPrice { get; set; }
    public bool ContemHotel { get; set; } = false;

    public Booking( 
        string nomePassageiro, 
        DateTime checkInData, 
        DateTime checkOutData, 
        decimal totalPrice)
    {
        Id = new Guid();
        NomePassageiro = nomePassageiro;
        CheckInData = checkInData;
        CheckOutData = checkOutData;
        TotalPrice = totalPrice;
    }

    public void AdicionarHotel()
    {
        ContemHotel = true;
    }
}
