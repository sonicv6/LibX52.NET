using System.Runtime.InteropServices;
namespace LibX52;

public static class LibX52IO
{
    const string libx52io = "libx52io";
    [DllImport(libx52io, CallingConvention = CallingConvention.Cdecl)]
    public static extern libx52io_error_code libx52io_init(out IntPtr dev);

    [DllImport(libx52io, CallingConvention = CallingConvention.Cdecl)]
    public static extern void libx52io_exit(IntPtr dev);

    [DllImport(libx52io, CallingConvention = CallingConvention.Cdecl)]
    public static extern libx52io_error_code libx52io_open(IntPtr dev);

    [DllImport(libx52io, CallingConvention = CallingConvention.Cdecl)]
    public static extern libx52io_error_code libx52io_close(IntPtr dev);

    [DllImport(libx52io, CallingConvention = CallingConvention.Cdecl)]
    public static extern libx52io_error_code libx52io_read_timeout(IntPtr dev, out libx52io_report report, int timeout_ms);

    [DllImport(libx52io, CallingConvention = CallingConvention.Cdecl)]
    public static extern libx52io_error_code libx52io_read(IntPtr dev, out libx52io_report report);

    [DllImport(libx52io, CallingConvention = CallingConvention.Cdecl)]
    public static extern libx52io_error_code libx52io_get_axis_range(IntPtr dev, libx52io_axis axis, out int min, out int max);
}

public enum libx52io_error_code : uint
{
    LIBX52IO_SUCCESS,
    LIBX52IO_ERROR_INIT_FAILURE,
    LIBX52IO_ERROR_NO_DEVICE,
    LIBX52IO_ERROR_INVALID,
    LIBX52IO_ERROR_CONN,
    LIBX52IO_ERROR_IO,
    LIBX52IO_ERROR_TIMEOUT
}

public enum libx52io_axis : uint
{
    LIBX52IO_AXIS_X,
    LIBX52IO_AXIS_Y,
    LIBX52IO_AXIS_RZ,
    LIBX52IO_AXIS_Z,
    LIBX52IO_AXIS_RX,
    LIBX52IO_AXIS_RY,
    LIBX52IO_AXIS_SLIDER,
    LIBX52IO_AXIS_THUMBX,
    LIBX52IO_AXIS_THUMBY,
    LIBX52IO_AXIS_HATX,
    LIBX52IO_AXIS_HATY,
    LIBX52IO_AXIS_MAX
}

public enum libx52io_button : uint
{
    LIBX52IO_BTN_TRIGGER,
    LIBX52IO_BTN_TRIGGER_2,
    LIBX52IO_BTN_FIRE,
    LIBX52IO_BTN_PINKY,
    LIBX52IO_BTN_A,
    LIBX52IO_BTN_B,
    LIBX52IO_BTN_C,
    LIBX52IO_BTN_D,
    LIBX52IO_BTN_E,
    LIBX52IO_BTN_T1_UP,
    LIBX52IO_BTN_T1_DN,
    LIBX52IO_BTN_T2_UP,
    LIBX52IO_BTN_T2_DN,
    LIBX52IO_BTN_T3_UP,
    LIBX52IO_BTN_T3_DN,
    LIBX52IO_BTN_POV_1_N,
    LIBX52IO_BTN_POV_1_E,
    LIBX52IO_BTN_POV_1_S,
    LIBX52IO_BTN_POV_1_W,
    LIBX52IO_BTN_POV_2_N,
    LIBX52IO_BTN_POV_2_E,
    LIBX52IO_BTN_POV_2_S,
    LIBX52IO_BTN_POV_2_W,
    LIBX52IO_BTN_CLUTCH,
    LIBX52IO_BTN_MOUSE_PRIMARY,
    LIBX52IO_BTN_MOUSE_SECONDARY,
    LIBX52IO_BTN_MOUSE_SCROLL_UP,
    LIBX52IO_BTN_MOUSE_SCROLL_DN,
    LIBX52IO_BTN_FUNCTION,
    LIBX52IO_BTN_START_STOP,
    LIBX52IO_BTN_RESET,
    LIBX52IO_BTN_PG_UP,
    LIBX52IO_BTN_PG_DN,
    LIBX52IO_BTN_UP,
    LIBX52IO_BTN_DN,
    LIBX52IO_BTN_SELECT,
    LIBX52IO_BTN_MODE_1,
    LIBX52IO_BTN_MODE_2,
    LIBX52IO_BTN_MODE_3,
    LIBX52IO_BUTTON_MAX
}

[StructLayout(LayoutKind.Sequential)]
public struct libx52io_report
{
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = (int)libx52io_axis.LIBX52IO_AXIS_MAX)]
    public int[] axis;
    [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.U1, SizeConst = (int)libx52io_button.LIBX52IO_BUTTON_MAX)]
    public bool[] button;
    public byte mode;
    public byte hat;
}