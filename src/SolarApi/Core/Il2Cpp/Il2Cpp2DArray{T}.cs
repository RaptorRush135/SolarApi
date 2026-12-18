namespace SolarApi.Il2Cpp;

using Il2CppInterop.Runtime.InteropTypes;

public sealed class Il2Cpp2DArray<T>
    where T : unmanaged
{
    private readonly Il2CppSystem.Array array;

    private readonly Func<T, Il2CppSystem.Object> box;

    public Il2Cpp2DArray(Il2CppObjectBase array, Func<T, Il2CppSystem.Object> box)
    {
        ArgumentNullException.ThrowIfNull(array);
        ArgumentNullException.ThrowIfNull(box);

        this.array = array.Cast<Il2CppSystem.Array>();
        this.box = box;
    }

    public int Length0 => this.array.GetLength(0);

    public int Length1 => this.array.GetLength(1);

    public T this[int index1, int index2]
    {
        get
        {
            var value = this.array.GetValue(index1, index2);
            return value.Unbox<T>();
        }

        set
        {
            var boxed = this.box(value);
            this.array.SetValue(boxed, index1, index2);
        }
    }

    public void Fill(T value)
    {
        int length0 = this.Length0;
        int length1 = this.Length1;
        for (int i = 0; i < length0; i++)
        {
            for (int j = 0; j < length1; j++)
            {
                this[i, j] = value;
            }
        }
    }
}
