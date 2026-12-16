using System.Text;

// Writes a Motion-JPEG .avi from JPEG frames - no ffmpeg or extra packages needed.
// Plays in VLC, Windows Media Player / Films & TV and Chrome-based viewers.
public sealed class MjpegAviWriter : IDisposable
{
    private readonly FileStream stream;
    private readonly BinaryWriter writer;
    private readonly List<(long Offset, int Size)> index = new();
    private readonly int fps;
    private long riffSizePos, totalFramesPos, avihBufferPos, strhLengthPos, strhBufferPos, moviSizePos, moviStart;
    private int maxFrameSize;
    private bool closed;

    public MjpegAviWriter(string path, int width, int height, int fps)
    {
        this.fps = fps;
        stream = new FileStream(path, FileMode.Create, FileAccess.Write);
        writer = new BinaryWriter(stream, Encoding.ASCII);
        WriteHeaders(width, height);
    }

    public int FrameCount => index.Count;

    public void AddFrame(byte[] jpeg)
    {
        long pos = stream.Position;
        writer.Write(Encoding.ASCII.GetBytes("00dc"));
        writer.Write(jpeg.Length);
        writer.Write(jpeg);
        if (jpeg.Length % 2 == 1)
        {
            writer.Write((byte)0);
        }

        index.Add((pos - moviStart, jpeg.Length));
        maxFrameSize = Math.Max(maxFrameSize, jpeg.Length);
    }

    public void Dispose()
    {
        if (closed)
        {
            return;
        }

        closed = true;
        long moviEnd = stream.Position;

        writer.Write(Encoding.ASCII.GetBytes("idx1"));
        writer.Write(index.Count * 16);
        foreach (var (offset, size) in index)
        {
            writer.Write(Encoding.ASCII.GetBytes("00dc"));
            writer.Write(0x10);   // AVIIF_KEYFRAME - every MJPEG frame is a key frame
            writer.Write((int)offset);
            writer.Write(size);
        }

        long end = stream.Position;
        Patch(riffSizePos, (int)(end - 8));
        Patch(totalFramesPos, index.Count);
        Patch(avihBufferPos, maxFrameSize);
        Patch(strhLengthPos, index.Count);
        Patch(strhBufferPos, maxFrameSize);
        Patch(moviSizePos, (int)(moviEnd - moviSizePos - 4));

        writer.Flush();
        stream.Dispose();
    }

    private void WriteHeaders(int width, int height)
    {
        Fourcc("RIFF"); riffSizePos = stream.Position; writer.Write(0); Fourcc("AVI ");

        Fourcc("LIST"); writer.Write(4 + 64 + 12 + 64 + 48); Fourcc("hdrl");

        Fourcc("avih"); writer.Write(56);
        writer.Write(1_000_000 / fps);       // microseconds per frame
        writer.Write(0);                     // max bytes per second
        writer.Write(0);                     // padding granularity
        writer.Write(0x10);                  // AVIF_HASINDEX
        totalFramesPos = stream.Position; writer.Write(0);
        writer.Write(0);                     // initial frames
        writer.Write(1);                     // streams
        avihBufferPos = stream.Position; writer.Write(0);
        writer.Write(width);
        writer.Write(height);
        writer.Write(new byte[16]);          // reserved

        Fourcc("LIST"); writer.Write(4 + 64 + 48); Fourcc("strl");

        Fourcc("strh"); writer.Write(56);
        Fourcc("vids"); Fourcc("MJPG");
        writer.Write(0);                     // flags
        writer.Write((short)0);              // priority
        writer.Write((short)0);              // language
        writer.Write(0);                     // initial frames
        writer.Write(1);                     // scale
        writer.Write(fps);                   // rate -> fps = rate / scale
        writer.Write(0);                     // start
        strhLengthPos = stream.Position; writer.Write(0);
        strhBufferPos = stream.Position; writer.Write(0);
        writer.Write(-1);                    // quality
        writer.Write(0);                     // sample size
        writer.Write((short)0); writer.Write((short)0);
        writer.Write((short)width); writer.Write((short)height);

        Fourcc("strf"); writer.Write(40);     // BITMAPINFOHEADER
        writer.Write(40);
        writer.Write(width);
        writer.Write(height);
        writer.Write((short)1);              // planes
        writer.Write((short)24);             // bit count
        Fourcc("MJPG");
        writer.Write(width * height * 3);
        writer.Write(0); writer.Write(0); writer.Write(0); writer.Write(0);

        Fourcc("LIST"); moviSizePos = stream.Position; writer.Write(0);
        moviStart = stream.Position;          // idx1 offsets are relative to the 'movi' fourcc
        Fourcc("movi");
    }

    private void Fourcc(string code) => writer.Write(Encoding.ASCII.GetBytes(code));

    private void Patch(long position, int value)
    {
        stream.Position = position;
        writer.Write(value);
        stream.Position = stream.Length;
    }

    // Reads width/height from a JPEG's SOF marker.
    public static (int Width, int Height) JpegSize(byte[] jpeg)
    {
        int i = 2;
        while (i + 9 < jpeg.Length)
        {
            if (jpeg[i] != 0xFF)
            {
                i++;
                continue;
            }

            byte marker = jpeg[i + 1];
            int length = (jpeg[i + 2] << 8) | jpeg[i + 3];
            bool isSof = marker >= 0xC0 && marker <= 0xCF && marker != 0xC4 && marker != 0xC8 && marker != 0xCC;
            if (isSof)
            {
                int height = (jpeg[i + 5] << 8) | jpeg[i + 6];
                int width = (jpeg[i + 7] << 8) | jpeg[i + 8];
                return (width, height);
            }

            i += 2 + length;
        }

        throw new InvalidDataException("No JPEG SOF marker found.");
    }
}
