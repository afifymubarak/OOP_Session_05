using OOP_Session_05.Question_01;
using OOP_Session_05.Question_02;
using OOP_Session_05.Question_03;
using static System.Net.Mime.MediaTypeNames;

namespace OOP_Session_05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question 01
            //Define an interface named IShape with a property Area and a method DisplayShapeInfo.
            //Create two interfaces, ICircle and IRectangle, that inherit from IShape.
            //Implement these interfaces in classes Circle and Rectangle. 
            //your implementation by creating instances of both classes and displaying their shape information.


            //ICircle circle = new Circle() { Radius = 10 };
            //circle.DisplayShapeInfo();

            //IRectangle rectangle = new Rectangle() { Width = 5, Height = 5 };
            //rectangle.DisplayShapeInfo();

            #endregion

            #region Question 02
            #region 1 - We start by defining the IAuthenticationService interface with two methods: AuthenticateUser and AuthorizeUser.The BasicAuthenticationService class implements this interface and provides the specific implementation for these methods.
            //AuthenticationService authenticationService = new AuthenticationService();
            //authenticationService.AuthenticateUser();
            //authenticationService.AuthorizeUser();

            #endregion
            #region 2-In the BasicAuthenticationService class, the AuthenticateUser method compares the provided username and password with the stored credentials. It returns true if the user is authenticated and false otherwise. The AuthorizeUser method checks if the user with the given username has the specified role. It returns true if the user is authorized and false otherwise.
            //AuthenticationService authenticationService = new AuthenticationService("afify", 1234);
            //authenticationService.AuthenticateUser();
            //AuthenticationService authenticationService01 = new AuthenticationService("afify",Role.Admin );
            //authenticationService01.AuthorizeUser();



            #endregion

            #endregion

            #region Question 03

            //INotificationService emailNotificationService = new EmailNotificationService();
            //INotificationService smsNotificationService= new SmsNotificationService();
            //INotificationService pushNotificationService = new PushNotificationService();
            //emailNotificationService.SendNotification("Afifykhaled2023@gmil.com", "emailNotificationService");
            //smsNotificationService.SendNotification("01000000000", "smsNotificationService");
            //pushNotificationService.SendNotification("01000000000", "pushNotificationService");

            #endregion

        }
    }
}
