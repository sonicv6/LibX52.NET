using System.Runtime.InteropServices;
namespace LibX52;

public static class LibX52
{
    const string libx52 = "libx52";

    [DllImport(libx52, CallingConvention = CallingConvention.Cdecl)]
    public static extern libx52_error_code libx52_init(out IntPtr dev);
    [DllImport(libx52, CallingConvention = CallingConvention.Cdecl)]
    public static extern libx52_error_code libx52_connect(IntPtr dev);

    [DllImport(libx52, CallingConvention = CallingConvention.Cdecl)]
    public static extern void libx52_exit(IntPtr dev);

    [DllImport(libx52, CallingConvention = CallingConvention.Cdecl)]
    public static extern libx52_error_code libx52_disconnect(IntPtr dev);

    [DllImport(libx52, CallingConvention = CallingConvention.Cdecl)]
    [return: MarshalAs(UnmanagedType.U1)]
    public static extern bool libx52_is_connected(IntPtr dev);

    [DllImport(libx52, CallingConvention = CallingConvention.Cdecl)]
    private static extern libx52_error_code libx52_set_text(IntPtr dev, int line, [MarshalAs(UnmanagedType.LPStr)] string text, int length);

    [DllImport(libx52, CallingConvention = CallingConvention.Cdecl)]
    public static extern libx52_error_code libx52_set_led_state(IntPtr dev, libx52_led_id led, libx52_led_state state);

    [DllImport(libx52, CallingConvention = CallingConvention.Cdecl)]
    public static extern libx52_error_code libx52_set_clock_timezone(IntPtr dev, libx52_clock_id clock, int offset);

    [DllImport(libx52, CallingConvention = CallingConvention.Cdecl)]
    public static extern libx52_error_code libx52_set_clock_format(IntPtr dev, libx52_clock_id clock, libx52_clock_format format);

    [DllImport(libx52, CallingConvention = CallingConvention.Cdecl)]
    public static extern libx52_error_code libx52_set_time(IntPtr dev, byte hour, byte minute);

    [DllImport(libx52, CallingConvention = CallingConvention.Cdecl)]
    public static extern libx52_error_code libx52_set_date(IntPtr dev, byte dd, byte mm, byte yy);

    [DllImport(libx52, CallingConvention = CallingConvention.Cdecl)]
    public static extern libx52_error_code libx52_set_date_format(IntPtr dev, libx52_date_format format);

    [DllImport(libx52, CallingConvention = CallingConvention.Cdecl)]
    public static extern libx52_error_code libx52_set_brightness(IntPtr dev, [MarshalAs(UnmanagedType.U1)] bool mfd, ushort brightness);

    [DllImport(libx52, CallingConvention = CallingConvention.Cdecl)]
    public static extern libx52_error_code libx52_set_shift(IntPtr dev, [MarshalAs(UnmanagedType.U1)] bool state);

    [DllImport(libx52, CallingConvention = CallingConvention.Cdecl)]
    public static extern libx52_error_code libx52_set_blink(IntPtr dev, [MarshalAs(UnmanagedType.U1)] bool state);

    [DllImport(libx52, CallingConvention = CallingConvention.Cdecl)]
    public static extern libx52_error_code libx52_update(IntPtr dev);
}

public enum libx52_clock_format
{
    LIBX52_CLOCK_FORMAT_12H,
    LIBX52_CLOCK_FORMAT_24H
}

public enum libx52_clock_id
{
    LIBX52_CLOCK_1,
    LIBX52_CLOCK_2,
    LIBX52_CLOCK_3
}

public enum libx52_date_format
{
    LIBX52_DATE_FORMAT_DDMMYY,
    LIBX52_DATE_FORMAT_MMDDYY,
    LIBX52_DATE_FORMAT_YYMMDD
}

public enum libx52_led_id
{
    LIBX52_LED_FIRE = 0x01,
    LIBX52_LED_A = 0x02,
    LIBX52_LED_B = 0x04,
    LIBX52_LED_D = 0x06,
    LIBX52_LED_E = 0x08,
    LIBX52_LED_T1 = 0x0a,
    LIBX52_LED_T2 = 0x0c,
    LIBX52_LED_T3 = 0x0e,
    LIBX52_LED_POV = 0x10,
    LIBX52_LED_CLUTCH = 0x12,
    LIBX52_LED_THROTTLE = 0x14,
}

public enum libx52_led_state
{
    LIBX52_LED_OFF,
    LIBX52_LED_ON,
    LIBX52_LED_STATE_RED,
    LIBX52_LED_STATE_AMBER,
    LIBX52_LED_STATE_GREEN,
}

public enum libx52_error_code
{
    LIBX52_SUCCESS,
    LIBX52_ERROR_INIT_FAILURE,
    LIBX52_ERROR_OUT_OF_MEMORY,
    LIBX52_ERROR_INVALID_PARAM,
    LIBX52_ERROR_NOT_SUPPORTED,
    LIBX52_ERROR_TRY_AGAIN,
    LIBX52_ERROR_OUT_OF_RANGE,
    LIBX52_ERROR_USB_FAILURE,
    LIBX52_ERROR_IO,
    LIBX52_ERROR_PERM,
    LIBX52_ERROR_NO_DEVICE,
    LIBX52_ERROR_NOT_FOUND,
    LIBX52_ERROR_BUSY,
    LIBX52_ERROR_TIMEOUT,
    LIBX52_ERROR_OVERFLOW,
    LIBX52_ERROR_PIPE,
    LIBX52_ERROR_INTERRUPTED,
}