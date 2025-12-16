using System;
using System.Runtime.InteropServices;
using Kamitsubakithm.Core.ChuniIO;

namespace Kamitsubakithm.Core.Native
{
    public class NativeChuniIO : NativeModule
    {
        public delegate ushort chuni_io_get_api_version();
        
        public delegate int chuni_io_jvs_init();
        
        public delegate void chuni_io_jvs_poll(out byte opbtn, out byte beams);
        
        public delegate void chuni_io_jvs_read_coin_counter(out ushort total);
        
        public delegate int chuni_io_slider_init();
        
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        public delegate void chuni_io_slider_start(ChuniIOSliderCallback callback);
        
        public delegate void chuni_io_slider_stop();
        
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        public delegate void chuni_io_slider_set_leds(byte[] rgb);
        
        public delegate int chuni_io_led_init();
        
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        public delegate void chuni_io_led_set_colors(byte board, byte[] rgb);

        public chuni_io_get_api_version GetApiVersion { get; set; }
        public chuni_io_jvs_init JvsInit { get; set; }
        public chuni_io_jvs_poll JvsPoll { get; set; }
        public chuni_io_jvs_read_coin_counter JvsReadCoinCounter { get; set; }
        public chuni_io_slider_init SliderInit { get; set; }
        public chuni_io_slider_start SliderStart { get; set; }
        public chuni_io_slider_stop SliderStop { get; set; }
        public chuni_io_slider_set_leds SliderSetLeds { get; set; }
        public chuni_io_led_init LedInit { get; set; }
        public chuni_io_led_set_colors LedSetColors { get; set; }
        
        public NativeChuniIO(string dllPath) : base(dllPath)
        {
            GetApiVersion = GetFunction<chuni_io_get_api_version>("chuni_io_get_api_version");
            JvsInit = GetFunction<chuni_io_jvs_init>("chuni_io_jvs_init");
            JvsPoll = GetFunction<chuni_io_jvs_poll>("chuni_io_jvs_poll");
            JvsReadCoinCounter = GetFunction<chuni_io_jvs_read_coin_counter>("chuni_io_jvs_read_coin_counter");
            SliderInit = GetFunction<chuni_io_slider_init>("chuni_io_slider_init");
            SliderStart = GetFunction<chuni_io_slider_start>("chuni_io_slider_start");
            SliderStop = GetFunction<chuni_io_slider_stop>("chuni_io_slider_stop");
            SliderSetLeds = GetFunction<chuni_io_slider_set_leds>("chuni_io_slider_set_leds");
            LedInit = GetFunction<chuni_io_led_init>("chuni_io_led_init");
            LedSetColors = GetFunction<chuni_io_led_set_colors>("chuni_io_led_set_colors");
        }
    }
}