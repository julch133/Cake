#include <iostream>
#include <string>
using namespace std;

class Cake
{
	public:
		void setdata(string topping, int diameter);
		float getPrice(int sizeChoice);
		
		Cake(string topping = "", int diameter = "");
		
	Private:
		string topping;
		int diameter;
		float price;		
};

int main{

}
