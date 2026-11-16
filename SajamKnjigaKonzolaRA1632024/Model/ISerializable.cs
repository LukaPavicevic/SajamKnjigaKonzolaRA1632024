namespace SajamKnjigaKonzolaRA1632024.Model
{
    public interface ISerializable
    {
        string[] ToCSV();
        void FromCSV(string[] values);
    }
}