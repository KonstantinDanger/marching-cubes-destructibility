namespace Entity.Components
{
    public interface ICrouchable 
    {
        public float InitialHeight { get; }
        public float CurrentHeight { get; }

        /// <summary>
        /// Returns current height
        /// </summary>
        /// <param name="isCrouching"></param>
        /// <param name="crouchHeight"></param>
        /// <param name="crouchAcceleration"></param>
        /// <returns></returns>
        float SetCrouch(bool isCrouching, float crouchHeight, float crouchAcceleration);
        void ResetHeightToDefault();
    }
}
