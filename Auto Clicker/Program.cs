using System;
using System.Runtime.InteropServices;
using System.Threading;

class Program
{
	[DllImport("user32.dll")]
	private static extern short GetAsyncKeyState(int vKey);

	[DllImport("user32.dll")]
	private static extern void mouse_event(uint dwFlags, uint dx, uint dy, uint cButtons, uint dwExtraInfo);

	private const int MOUSEEVENTF_LEFTDOWN = 0x02;
	private const int MOUSEEVENTF_LEFTUP = 0x04;

	static void Main()
	{
		// Senin istediğin mesaj
		Console.WriteLine("Subscribe to sero_1205 and turn on notifications");

		// Kullanıcıdan interval al
		Console.Write("Enter click interval (ms): ");
		int interval;
		if (!int.TryParse(Console.ReadLine(), out interval) || interval < 10)
			interval = 10;

		Console.WriteLine("Press Numpad7 to start/stop, ESC to exit.");

		bool running = false;
		Thread clickThread = null;

		while (true)
		{
			// ESC → çıkış
			if ((GetAsyncKeyState(0x1B) & 0x8000) != 0) // VK_ESCAPE
			{
				running = false;
				clickThread?.Join();
				break;
			}

			// Numpad7 → başlat/durdur
			if ((GetAsyncKeyState(0x67) & 0x8000) != 0) // VK_NUMPAD7
			{
				if (!running)
				{
					running = true;
					clickThread = new Thread(() =>
					{
						while (running)
						{
							mouse_event(MOUSEEVENTF_LEFTDOWN | MOUSEEVENTF_LEFTUP, 0, 0, 0, 0);
							Thread.Sleep(interval);
						}
					});
					clickThread.IsBackground = true;
					clickThread.Start();
					Console.WriteLine($"Started ({interval} ms)");
				}
				else
				{
					running = false;
					clickThread?.Join();
					Console.WriteLine("Stopped");
				}

				Thread.Sleep(500); // tuşa basılı kalınca tekrar tetiklenmesin
			}
		}
	}
}