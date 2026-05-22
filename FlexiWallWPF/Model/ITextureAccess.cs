namespace FlexiWallWPF.Model
{
    public interface ITextureAccess<T> where T: class
    {
        T Load(string connectionString);

        void Save(string connectionString, T repository);
    }
}
