Console.WriteLine("Hello, World!");

string name = "Rahul Chaudhari";
int age = 23;
string address = "Kathmandu, Nepal";
string email = "rahul@example.com";
double height = 5.8;
bool isStudent = true;
char gender = 'M';
DateTime dateOfBirth = new DateTime(2003, 1, 1);

Console.WriteLine("My name is: " + name);
Console.WriteLine("My age is: " + age);
Console.WriteLine("My address is: " + address);
Console.WriteLine("My email is: " + email);
Console.WriteLine("My height is: " + height + " feet");
Console.WriteLine("My gender is: " + gender);
Console.WriteLine("My date of birth is: " + dateOfBirth.ToShortDateString());
Console.WriteLine("Am I a student? " + isStudent);