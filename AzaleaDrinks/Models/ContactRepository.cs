using System;

namespace AzaleaDrinks.Models
{
    public static class ContactRepository
    {
        public static void Save(string name, string email, string message)
        {
            using (AzaleaDrinks.Entities1 db = new AzaleaDrinks.Entities1())
            {
                Contact contact = new Contact
                {
                    FullName = name.Trim(),
                    Email = email.Trim(),
                    Message = message.Trim(),
                    CreatedAt = DateTime.Now
                };

                db.Contacts.Add(contact);
                db.SaveChanges();
            }
        }
    }
}