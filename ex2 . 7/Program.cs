using ex2_._7;

Console.WriteLine("enter the distance");
double dis = Convert.ToDouble(Console.ReadLine());
Console.WriteLine("enter the delevary method(1=drone , 2=bike , 3=car)");
int delevaryMethod = Convert.ToInt32(Console.ReadLine());

Delevary delevary1;

switch (delevaryMethod)
{
    case 1:
        delevary1 = new Drone(dis);
        break;
    case 2:
        delevary1 = new Bike(dis);
        break;
    case 3:
        delevary1 = new Car(dis);
        break;
    default:
        Console.WriteLine("invaled input");
        break;
}

delevary1.calcTime();

