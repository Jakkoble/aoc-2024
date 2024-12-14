var reader = new StreamReader("input.txt");
List<Block> data = Helper.ParseStreamToDataLine(reader);
List<Block> dataCopy = [.. data];

// Optimize the string line
while (true)
{
    int indexOfFreeSpace = Helper.FindIndexOfFreeSpace(data);
    int indexOfLastBlock = Helper.IndexOfLastBlock(data);
    if (indexOfFreeSpace > indexOfLastBlock) break;
    data[indexOfFreeSpace] = data[indexOfLastBlock];
    data[indexOfLastBlock] = new FreeBlock();
}

Console.WriteLine($"Checksum: {Helper.CalculateCheckSum(data)}");

// PART 2

data = dataCopy;
FileBlock? blockWithLargestID = (FileBlock?)data.Where(block => block is FileBlock).MaxBy(block => ((FileBlock)block).ID);
if (blockWithLargestID == null) return;

// Optimize the string line
for (long i = blockWithLargestID.ID; i >= 0; i--)
{
    List<int> indicesOfBlocks = Helper.FindIndicesOfBlocks(i, data);
    List<int>? freeSpaces = Helper.FindIndicesOfFreeSpaces(indicesOfBlocks, data);
    if (freeSpaces == null) continue;
    for (int j = 0; j < indicesOfBlocks.Count; j++)
    {
        int blockIndex = indicesOfBlocks[j];
        int freeIndex = freeSpaces[j];
        data[freeIndex] = data[blockIndex];
        data[blockIndex] = new FreeBlock();
    }
}

Console.WriteLine($"New Checksum: {Helper.CalculateCheckSum(data)}");