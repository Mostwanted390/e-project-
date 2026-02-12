
using JavaFlorist.Data;
using Microsoft.AspNetCore.Mvc;
using System;
namespace java_florist.Controllers;// Apne project ka namespace yahan lagayen



    public class CartController : Controller
    {
        // Database Context (Agar Entity Framework use kar rahe hain)
        private readonly MyDbContext _context;

        public CartController(MyDbContext context)
        {
            _context = context;
        }

        // Ye wo Action hai jab user 'Pay' button par click karega
        public IActionResult Checkout(Order orderDetails)
        {
            // 1. Order ki Current Time lein
            DateTime orderTime = DateTime.Now;

            // 2. Delivery Date Calculate karein (Neeche wala private function call kar rahe hain)
            DateTime estimatedDelivery = CalculateDeliveryDate(orderTime);

            // 3. Database save karne se pehle Delivery Date set karein
            orderDetails.DeliveryDate = estimatedDelivery;

            // 4. Database mein Order save karein (Yahan aapka EF Core code aayega)
            // _context.Orders.Add(orderDetails);
            // _context.SaveChanges();

            // 5. User ko Delivery Date dikhayein (Confirmation Page par)
            ViewBag.DeliveryDate = estimatedDelivery;

            return View("OrderConfirmation", orderDetails);
        }

        // --- YE LOGIC NIHAYE NIHAYE ZAROORI HAI (Yahan paste karein) ---

        // Ye private method sirf is controller mein use hoga
        private DateTime CalculateDeliveryDate(DateTime orderDate)
        {
            // Florist working hours (9:00 AM to 9:00 PM)
            TimeSpan startWork = new TimeSpan(9, 0, 0);
            TimeSpan endWork = new TimeSpan(21, 0, 0); // 9 PM

            // Delivery time limit 5 hours
            TimeSpan deliveryDuration = TimeSpan.FromHours(5);

            // Case 1: Agar order 9 AM se pehle hua (Subah 9 baje se pehle)
            if (orderDate.TimeOfDay < startWork)
            {
                // Maan lein order 9 AM par hua
                DateTime estimatedDelivery = orderDate.Date + startWork + deliveryDuration;

                // Agar delivery 9 PM se pehle ho gayi -> Same Day
                if (estimatedDelivery.TimeOfDay <= endWork)
                    return estimatedDelivery;
                else
                    return estimatedDelivery.AddDays(1); // Warna Next Day
            }
            // Case 2: Agar order working hours ke darmiyan hua (9 AM - 9 PM)
            else if (orderDate.TimeOfDay >= startWork && orderDate.TimeOfDay < endWork)
            {
                DateTime estimatedDelivery = orderDate + deliveryDuration;

                // Check karein ke kya delivery time 9 PM ke andar hai?
                if (estimatedDelivery.TimeOfDay <= endWork)
                    return estimatedDelivery; // Same Day Delivery
                else
                    return estimatedDelivery.AddDays(1); // Next Day Delivery
            }
            // Case 3: Agar order 9 PM ke baad hua (Raat ko)
            else
            {
                // Kal subah 9 AM se count karein
                DateTime nextDayStart = orderDate.Date.AddDays(1) + startWork;
                DateTime estimatedDelivery = nextDayStart + deliveryDuration;
                return estimatedDelivery; // Next Day hi hoga
            }
        }
    }

