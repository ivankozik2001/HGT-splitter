using System.Buffers.Binary;
public class Splitter
{
    static int size_of_original_map = 1201;
    static int grid_size = 10;


    public static int[,] Reader(string input)
    {
        if (!File.Exists(input))
        {
            throw new FileNotFoundException("File not found", input);
        }
        byte[] dataOfBytes = File.ReadAllBytes(input);
        int size = size_of_original_map;
        int[,] mapOfHeigth = new int[size, size];

        for (int i = 0; i < size; i++)
        {
            for (int j = 0; j < size; j++)
            {
                var index = 2 * (i * size + j);
                short valueInDecimal = BinaryPrimitives.ReadInt16BigEndian(dataOfBytes.AsSpan(index, 2));
                mapOfHeigth[i, j] = valueInDecimal;
                // System.Console.Write(valueInDecimal + " ");
            }
            // System.Console.WriteLine();
        }
        return mapOfHeigth;
    }


    public static void HgtFiles(string input, string output)
    {
        string[] files = Directory.GetFiles(input, "*.hgt");
        Directory.CreateDirectory(output);
        foreach (var file in files)
        {
            string outputDirectory = Path.Combine(output, Path.GetFileNameWithoutExtension(file));
            Directory.CreateDirectory(outputDirectory);
            int [,][,] splitter = SplitterOfFiles(Reader(file));
            for (int i=0; i<splitter.GetLength(0); i++)
            {
                for (int j=0; j<splitter.GetLength(1); j++)
                {
                    string newFileName = ConvertName(file, i, j);
                    if (newFileName == null)
                    {
                        throw new ArgumentException("Invalid file name format", nameof(file));
                    }
                    string fullPath = Path.Combine(output,outputDirectory, newFileName);
                    using (var fs = new FileStream(fullPath, FileMode.Create, FileAccess.Write))
                    {
                        for (int k = 0; k < splitter[i, j].GetLength(0); k++)
                        {
                            for (int a = 0; a < splitter[i, j].GetLength(1); a++)
                            {
                                short valueToWrite = (short)splitter[i, j][k, a];
                                byte[] bytes = new byte[2];
                                BinaryPrimitives.WriteInt16BigEndian(bytes, valueToWrite);
                                fs.Write(bytes, 0, 2);
                            }
                        }
                    }
                }
            }
            System.Console.WriteLine("File " + Path.GetFileName(file) + " processed.");
            // System.Console.WriteLine(Reader(file));
        }
        System.Console.WriteLine($"Processed {files.Length} files.");

    }
    public static int[,][,] SplitterOfFiles(int[,] array)
    {
        if (array.GetLength(0) != size_of_original_map || array.GetLength(1) != size_of_original_map)
        {
            throw new ArgumentException("Array must be 1201x1201", nameof(array));
        }

        int[,][,] result = new int[grid_size, grid_size][,];

        int baseBlock = size_of_original_map / grid_size;   // 120

        int remainder = size_of_original_map % grid_size;   // 1


        for (int i = 0; i < grid_size; i++)
        {
            for (int j = 0; j < grid_size; j++)
            {
                int x_offset = i * baseBlock;
                int y_offset = j * baseBlock;

                int i_ofBlock;
                if (i == grid_size - 1) 
                {
                    i_ofBlock = baseBlock + remainder;
                }
                else 
                {
                    i_ofBlock = baseBlock;
                }

                int j_ofBlock;

                if (j == grid_size - 1) 
                {
                    j_ofBlock = baseBlock + remainder;
                }
                else 
                {
                    j_ofBlock = baseBlock;
                }

                result[i, j] = new int[i_ofBlock, j_ofBlock];

                // System.Console.WriteLine($"i={i} j={j} x={x_offset} y ={y_offset}");
                
                for (int k = 0; k < i_ofBlock; k++)
                {
                    for (int a = 0; a < j_ofBlock; a++)
                    {
                        result[i, j][k, a] = array[k + x_offset, a + y_offset];
                    }
                }
            }
        }
        return result;
    }


    public static string ConvertName(string path, int i, int j)
    {
        var fileName = Path.GetFileNameWithoutExtension(path);
        if (fileName.Length < 7)
        {
            throw new ArgumentException("Invalid file name format", nameof(path));
        }
        char latitude = fileName[0];
        int latDegrees = int.Parse(fileName.Substring(1, 2));
        char longitude = fileName[3];
        int lonDegrees = int.Parse(fileName.Substring(4, 3));

        string finalName = $"{latitude}{latDegrees:D2}_{i + 1:D2}_{longitude}{lonDegrees:D3}_{j + 1:D2}.hgt";
        return finalName;
    }

}