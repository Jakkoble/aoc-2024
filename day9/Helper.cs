public static class Helper
{
    public static List<Block> ParseStreamToDataLine(StreamReader reader)
    {
        List<Block> blocks = [];
        long id = 0;

        // Convert the chars to a single string
        bool readBlock = true;
        int code;
        while ((code = reader.Read()) != -1)
        {
            int amount = int.Parse(((char)code).ToString());
            if (readBlock)
            {
                blocks.AddRange(FileBlock.Generate(id++, amount));
                readBlock = false;
            }
            else
            {
                blocks.AddRange(FreeBlock.Generate(amount));
                readBlock = true;
            }
        }
        return blocks;
    }

    public static int FindIndexOfFreeSpace(List<Block> input) => input.FindIndex(block => block is FreeBlock);

    public static int IndexOfLastBlock(List<Block> input) => input.FindLastIndex(block => block is FileBlock);

    public static long CalculateCheckSum(List<Block> input)
    {
        long sum = 0;
        for (int i = 0; i < input.Count; i++)
        {
            if (input[i] is FreeBlock) continue;
            FileBlock block = (FileBlock)input[i];
            sum += i * long.Parse(block.ID.ToString());
        }
        return sum;
    }

    public static List<int> FindIndicesOfBlocks(long id, List<Block> data)
    {
        List<int> indices = [];
        for (int i = 0; i < data.Count; i++)
        {
            if (data[i] is FreeBlock) continue;
            if ((data[i] as FileBlock)?.ID != id) continue;
            indices.Add(i);
        }
        return indices;
    }

    public static List<int>? FindIndicesOfFreeSpaces(List<int> blockIndices, List<Block> data)
    {
        for (int i = 0; i < data.Count; i++)
        {
            if (data[i] is FileBlock) continue;

            List<int> foundIndices = [];
            for (int j = i; j < i + blockIndices.Count; j++)
            {
                if (j > data.Count - 1) break;
                if (data[j] is FileBlock) break;
                foundIndices.Add(j);
            }
            if (foundIndices.Count != blockIndices.Count) continue;
            if (foundIndices.Any(foundIndex => blockIndices.Any(blockIndex => blockIndex < foundIndex))) break;
            return foundIndices;
        }
        return null;
    }
}

public abstract class Block;

public class FileBlock(in long id) : Block
{
    public long ID = id;

    public static IEnumerable<FileBlock> Generate(long id, int amount) => Enumerable.Range(1, amount).Select(_ => new FileBlock(id));
}

public class FreeBlock : Block
{
    public static IEnumerable<FreeBlock> Generate(int amount) => Enumerable.Range(1, amount).Select(_ => new FreeBlock());
}