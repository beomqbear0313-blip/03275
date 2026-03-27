using System;

public class Student
{
	private int ID;
	private string Name;
	private Test Score;
	private static int Count;

	public Student( int id, string n, int m, int f)
	{
		ID= id;
		Name= n;
		Score = new Test(m, f);
		Count++;
    }

	public string GetStudent()
	{
		string str = "";

		str = "學生編號:" + ID.ToString();
		str += "\n學生姓名:" + Name;
		str += "\n學生期中考試:" + Score.GetMid();
		str += "\n學生期末考試:" +Score.GetFinal();
		return str;	
	}

	public static StdCount()
	{
		return Count;
    }
}
