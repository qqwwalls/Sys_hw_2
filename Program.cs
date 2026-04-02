using System.Runtime.InteropServices;

internal static class NativeMethods
{
    private const string LibraryName = "libpointmanager.so";

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    internal static extern IntPtr CreatePointManager();

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void DestroyPointManager(IntPtr manager);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void PointManager_AddPoint(IntPtr manager, int x, int y);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int PointManager_RemovePoint(IntPtr manager, int index);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int PointManager_GetPoint(IntPtr manager, int index, out int x, out int y);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int PointManager_Count(IntPtr manager);
}

internal static class Program
{
    private static void Main()
    {
        IntPtr manager = NativeMethods.CreatePointManager();
        if (manager == IntPtr.Zero)
        {
            Console.WriteLine("Не вдалося створити PointManager");
            return;
        }

        try
        {
            NativeMethods.PointManager_AddPoint(manager, 10, 20);
            NativeMethods.PointManager_AddPoint(manager, -5, 7);
            NativeMethods.PointManager_AddPoint(manager, 100, 200);

            Console.WriteLine($"Кількість точок після додавання: {NativeMethods.PointManager_Count(manager)}");

            for (int i = 0; i < NativeMethods.PointManager_Count(manager); i++)
            {
                int result = NativeMethods.PointManager_GetPoint(manager, i, out int x, out int y);
                Console.WriteLine(result == 1
                    ? $"Точка[{i}] = ({x}, {y})"
                    : $"Не вдалося отримати точку з індексом {i}");
            }

            int removeResult = NativeMethods.PointManager_RemovePoint(manager, 1);
            Console.WriteLine(removeResult == 1 ? "Точку з індексом 1 видалено" : "Не вдалося видалити точку з індексом 1");

            Console.WriteLine($"Кількість точок після видалення: {NativeMethods.PointManager_Count(manager)}");

            int invalidGet = NativeMethods.PointManager_GetPoint(manager, 10, out _, out _);
            Console.WriteLine(invalidGet == 0 ? "Коректно: індекс 10 не існує" : "Помилка: індекс 10 не мав існувати");
        }
        finally
        {
            NativeMethods.DestroyPointManager(manager);
        }
    }
}
