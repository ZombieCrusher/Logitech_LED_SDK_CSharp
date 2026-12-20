using System;

namespace LogitechSDK
{
    /// <summary>
    /// Represents the brightness level of an LED.
    /// </summary>
    public struct LEDBrightness
    {
        /// <summary>
        /// Gets or sets the red intensity.
        /// </summary>
        public sbyte RedIntensity { get; set { field = ( sbyte ) Math.Clamp( ( int ) value, 0, 100 ); } }

        /// <summary>
        /// Gets or sets the green intensity.
        /// </summary>
        public sbyte GreenIntensity{ get; set { field = ( sbyte ) Math.Clamp( ( int ) value, 0, 100 ); } }

        /// <summary>
        /// Gets or sets the blue intensity.
        /// </summary>
        public sbyte BlueIntensity { get; set { field = ( sbyte )Math.Clamp( ( int ) value, 0, 100 ); } }
    }
}