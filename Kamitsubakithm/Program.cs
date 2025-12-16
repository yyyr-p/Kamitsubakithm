using System;
using System.Collections.Generic;
using System.Threading;
using Kamitsubakithm.Core.ChuniIO;
using Kamitsubakithm.Core.Native;
using WindowsInput;
using WindowsInput.Native;

const byte THRESHOLD = 16;
const byte R = 96;
const byte G = 34;
const byte B = 255;

const int BLOCKS_COUNT = 7;
int[] BLOCKS_START = new[] { 3, 5, 7, 9, 11, 13, 16 };
VirtualKeyCode[] BLOCKS_KEY = new[]
{
    VirtualKeyCode.OEM_1,
    VirtualKeyCode.VK_L,
    VirtualKeyCode.VK_K,
    VirtualKeyCode.VK_F,
    VirtualKeyCode.VK_D,
    VirtualKeyCode.VK_S,
    VirtualKeyCode.VK_A
};

var chuniIO = new ChuniIO("brokenithm.dll");

var version = chuniIO.GetApiVersion();
Console.WriteLine($"API Version: {version:X4}");

chuniIO.JvsInit();
chuniIO.SliderInit();
chuniIO.LedInit();

var pressure = new byte[32];
var led = new byte[96];
var downsampled_pressure = new byte[16];
var led_state = new bool[32];

var input_state = new bool[7];
var last_input_state = new bool[7];

unsafe
{
    chuniIO.SliderStart(delegate(byte* _pressure)
    {
        for (var i = 0; i < 32; i++)
        {
            pressure[i] = _pressure[i];
        }
    });
}

var input = new InputSimulator();

while (true)
{
    Thread.Sleep(1);

    chuniIO.JvsPoll(out var _, out var _);
    chuniIO.JvsReadCoinCounter(out var _);

    for (var i = 0; i < 32; i += 2)
    {
        downsampled_pressure[i / 2] = (byte)((pressure[i] + pressure[i + 1]) / 2);
    }
    for (var i = 0; i < 32; i += 2)
    {
        led_state[i] = downsampled_pressure[i / 2] > THRESHOLD;
        led_state[i + 1] = downsampled_pressure[i / 2] > THRESHOLD;
    }
    for (int i = 0; i < 32; i++)
    {
        led[i * 3] = led_state[i] ? B : (byte)0;
        led[i * 3 + 1] = led_state[i] ? R : (byte)0;
        led[i * 3 + 2] = led_state[i] ? G : (byte)0;
    }
    chuniIO.SliderSetLeds(led);

    int id = 0;
    for (int i = 0; i < BLOCKS_COUNT; i++)
    {
        bool state = false;
        for (; id < BLOCKS_START[i]; id++)
        {
            state |= downsampled_pressure[id] > THRESHOLD;
        }
        input_state[i] = state;
    }
    for (int i = 0; i < BLOCKS_COUNT; i++)
    {
        if (input_state[i] != last_input_state[i])
        {
            var state = input_state[i];
            if (state)
            {
                input.Keyboard.KeyDown(BLOCKS_KEY[i]);
            }
            else
            {
                input.Keyboard.KeyUp(BLOCKS_KEY[i]);
            }
            last_input_state[i] = state;
        }
    }
}
