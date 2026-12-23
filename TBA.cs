string fileName = "BMovie.txt";

using (StreamReader sr = new StreamReader(fileName)) {
	string line;

	while((line = sr.ReadLine()) != null) {
		Console.WriteLine(line);
	}
}
