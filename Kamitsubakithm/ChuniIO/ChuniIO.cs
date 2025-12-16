using System;
using Kamitsubakithm.Core.Native;

namespace Kamitsubakithm.Core.ChuniIO
{
    public class ChuniIO
    {
        private readonly NativeChuniIO _nativeChuniIO;

        public ChuniIO(string dllPath)
        {
            _nativeChuniIO = new NativeChuniIO(dllPath);
        }
        
        /// <summary>
        /// Get the version of the Chunithm IO API that this DLL supports. 
        /// </summary>
        /// <returns>
        /// A positive 16-bit integer, where the high byte is the major version and the low byte is the minor version (as defined by the Semantic Versioning standard).
        /// </returns>
        /// <remarks>
        /// The latest API version as of this writing is 0x0101.
        /// </remarks>
        public ushort GetApiVersion()
        {
            return _nativeChuniIO.GetApiVersion();
        }

        /// <summary>
        /// Initialize JVS-based input. This function will be called before any other
        /// chuni_io_jvs_*() function calls. Errors returned from this function will
        /// manifest as a disconnected JVS bus.
        /// </summary>
        /// <remarks>
        /// All subsequent calls may originate from arbitrary threads and some may
        /// overlap with each other. Ensuring synchronization inside your IO DLL is
        /// your responsibility.
        /// <para>
        /// Minimum API version: 0x0100
        /// </para>
        /// </remarks>
        public void JvsInit()
        {
            _nativeChuniIO.JvsInit();
        }

        /// <summary>
        /// Poll JVS input.
        /// </summary>
        /// <param name="opbtn">The cabinet test/service state, where bit 0 is Test and Bit 1 is Service.</param>
        /// <param name="beams">The IR beams that are currently broken, where bit 0 is the
        /// lowest IR beam and bit 5 is the highest IR beam, for a total of six beams.</param>
        /// <remarks>
        /// Both bit masks are active-high.
        /// <para>
        /// Note that you cannot instantly break the entire IR grid in a single frame to
        /// simulate hand movement; this will be judged as a miss. You need to simulate
        /// a gradual raising and lowering of the hands. Consult the proof-of-concept
        /// implementation for details.
        /// </para>
        /// <para>
        /// NOTE: Previous releases of Segatools mapped the IR beam inputs incorrectly.
        /// Please ensure that you advertise an API version of at least 0x0101 so that
        /// the correct mapping can be used.
        /// </para>
        /// <para>
        /// Minimum API version: 0x0100
        /// </para>
        /// <para>
        /// Latest API version: 0x0101
        /// </para>
        /// </remarks>
        public void JvsPoll(out byte opbtn, out byte beams)
        {
            _nativeChuniIO.JvsPoll(out opbtn, out beams);
        }

        /// <summary>
        /// Read the coin counter.
        /// </summary>
        /// <param name="total">The total number of coins inserted.</param>
        /// <remarks>
        /// This value should be incremented
        /// for every coin detected by the coin acceptor mechanism. This count does not
        /// need to persist beyond the lifetime of the process.
        /// <para>
        /// Minimum API version: 0x0100
        /// </para>
        /// </remarks>
        public void JvsReadCoinCounter(out ushort total)
        {
            _nativeChuniIO.JvsReadCoinCounter(out total);
        }

        /// <summary>
        /// Initialize touch slider emulation. This function will be called before any
        /// other chuni_io_slider_*() function calls.
        /// </summary>
        /// <remarks>
        /// All subsequent calls may originate from arbitrary threads and some may
        /// overlap with each other. Ensuring synchronization inside your IO DLL is
        /// your responsibility.
        /// <para>
        /// Minimum API version: 0x0100
        /// </para>
        /// </remarks>
        public void SliderInit()
        {
            _nativeChuniIO.SliderInit();
        }

        /* Chunithm touch slider layout:

                                    ^^^ Toward screen ^^^

        ----+----+----+----+----+----+----+----+----+----+----+----+----+----+----+----+
        31 | 29 | 27 | 25 | 23 | 21 | 19 | 17 | 15 | 13 | 11 |  9 |  7 |  5 |  3 |  1 |
        ----+----+----+----+----+----+----+----+----+----+----+----+----+----+----+----+
        32 | 30 | 28 | 26 | 24 | 22 | 20 | 18 | 16 | 14 | 12 | 10 |  8 |  6 |  4 |  2 |
        ----+----+----+----+----+----+----+----+----+----+----+----+----+----+----+----+

        There are a total of 32 regions on the touch slider. Each region can return
        an 8-bit pressure value. The operator menu allows the operator to adjust the
        pressure level at which a region is considered to be pressed; the factory
        default value for this setting is 20. */

        /// <summary>
        /// Start polling the slider. Your DLL must start a polling thread and call the
        /// supplied function periodically from that thread with new input state. The
        /// update interval is up to you, but if your input device doesn't have any
        /// preferred interval then 1 kHz is a reasonable maximum frequency.
        /// </summary>
        /// <param name="callback">The callback to be called when the slider is touched.</param>
        /// <remarks>
        /// Note that you do have to have to call the callback "occasionally" even if
        /// nothing is changing, otherwise the game will raise a comm timeout error.
        /// <para>
        /// Minimum API version: 0x0100
        /// </para>
        /// </remarks>
        public void SliderStart(ChuniIOSliderCallback callback)
        {
            _nativeChuniIO.SliderStart(callback);
        }

        /// <summary>
        /// Stop polling the slider. You must cease to invoke the input callback before
        /// returning from this function.
        /// </summary>
        /// <remarks>
        /// This *will* be called in the course of regular operation. For example,
        /// every time you go into the operator menu the slider and all of the other I/O
        /// on the cabinet gets restarted.
        /// <para>
        /// Following on from the above, the slider polling loop *will* be restarted
        /// after being stopped in the course of regular operation. Do not permanently
        /// tear down your input driver in response to this function call.
        /// </para>
        /// <para>
        /// Minimum API version: 0x0100
        /// </para>
        /// </remarks>
        public void SliderStop()
        {
            _nativeChuniIO.SliderStop();
        }

        /// <summary>
        /// Update the RGB lighting on the slider. A pointer to an array of 32 * 3 = 96
        /// bytes is supplied. The illuminated areas on the touch slider are some
        /// combination of rectangular regions and dividing lines between these regions
        /// but the exact mapping of this lighting control buffer is still TBD.
        /// </summary>
        /// <param name="rgb">The RGB lighting values, one byte per slider cell.</param>
        /// <remarks>
        /// <para>
        /// Minimum API version: 0x0100
        /// </para>
        /// </remarks>
        public void SliderSetLeds(byte[] rgb)
        {
            if (rgb.Length != 96)
            {
                throw new ArgumentException("RGB array must be 96 bytes long");
            }
            _nativeChuniIO.SliderSetLeds(rgb);
        }

        /// <summary>
        /// Initialize LED emulation. This function will be called before any
        /// other chuni_io_led_*() function calls.
        /// </summary>
        /// <remarks>
        /// All subsequent calls may originate from arbitrary threads and some may
        /// overlap with each other. Ensuring synchronization inside your IO DLL is
        /// your responsibility.
        /// <para>
        /// Minimum API version: 0x0102
        /// </para>
        /// </remarks>
        public void LedInit()
        {
            _nativeChuniIO.LedInit();
        }

        /// <summary>
        /// Update the RGB LEDs.
        /// </summary>
        /// <param name="board">The board to update, 0 for left and 1 for right.</param>
        /// <param name="rgb">The RGB lighting values, one byte per LED.</param>
        /// <remarks>
        /// <para>
        /// Minimum API version: 0x0102
        /// </para>
        /// </remarks>
        public void LedSetColors(byte board, byte[] rgb)
        {
            if (rgb.Length != 189)
            {
                throw new ArgumentException("RGB array must be 189 bytes long");
            }
            _nativeChuniIO.LedSetColors(board, rgb);
        }
    }
}