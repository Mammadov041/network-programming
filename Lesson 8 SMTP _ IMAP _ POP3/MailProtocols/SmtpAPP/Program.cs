using System.Net;
using System.Net.Mail;

Console.WriteLine("Smtp start ....");
// ----------------------------------------------------------------------
var fromEmail = "j.atamoghlanov98@gmail.com";
var fromPassword = "hbev mhym ruzm crbz";

var smtpEmail = new SmtpClient("smtp.gmail.com", 587);
smtpEmail.EnableSsl = true;
smtpEmail.Credentials = new NetworkCredential(fromEmail, fromPassword);


var mail = new MailMessage(fromEmail,"catamoglanov@gmail.com");
mail.Subject = "Test";
mail.Body = "<h1>Test Body</h1>";
mail.IsBodyHtml = true;


//mail.To.Add("catamoglanov@gmail.com");
//mail.From = new MailAddress(fromEmail);


smtpEmail.Send(mail);








