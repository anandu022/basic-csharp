using System;
namespace classes{
	
	class Car{
		
		private string brand;
		private int speed;
		
		public string Brand{
			get { return brand;	}	//get { ... } → What should happen when someone reads the property
		}
		
		public int Speed{
			get { return speed;	}
			set	{	//set { ... } → What should happen when someone writes to the property
				if (value<0){	speed = 0;	}
				else speed = value;
			}
		}
		
		public Car(string b, int s){
			brand = b;
			speed = s;
		}
		
		public void Accelerate(int x){
			speed = speed+x;
		}
		
		public void Brake(int x){
			speed = speed-x;
		}
		
		public void Display(){
			Console.WriteLine($"Car : {brand} Speed : {speed}");
		}
	}
	
	class Main_Prog{
		public static void Main(){
			Car c1 = new Car("Toyota", 100);
			c1.Display();
			c1.Accelerate(200);
			c1.Display();
			c1.Brake(50);
			c1.Display();
		}
	}
}
