using System;
namespace School.ErrorHandelers
{
	public interface IformatInput
	{
		public bool InvalidFormat(string input);
		public bool InvalidFormat1(int input1);
	}


	public class ValidFormat : IformatInput
	{
        public bool InvalidFormat(string input)
		{
			bool Valid1 = int.TryParse(input,out int result1);
			return Valid1;
		}
		public bool InvalidFormat1(int input1)
		{
			bool Valid = true;
			return Valid;
		}

		//public bool InvalidFormat1(int input1)
		//{
		//	bool Valid = int.TryParse(input1.ToString(), out int result);
		//	return Valid;
		//}

	}
}

