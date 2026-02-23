namespace amadeus.resources
{
    /// <summary>
    /// An Contact object.
    /// </summary>
    public class Contact
    {
        internal Contact() { }

        /// <summary>
        /// Gets or sets the type of the phone.
        /// </summary>
        /// <value>The type of the phone.</value>
        public List<Phone> phones { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string emailAddress { get; set; }
    }
}
