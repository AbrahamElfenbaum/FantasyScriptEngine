using System;
using System.Collections.Generic;
using System.Text;

namespace FantasyScriptEngine.Core
{
    /// <summary>
    /// Provides the base implementation for script elements that can be locked or unlocked.
    /// </summary>
    public abstract class ScriptElement
    {
        /// <summary>
        /// Gets a value indicating whether the script element is locked.
        /// </summary>
        public bool IsLocked { get; private set; }

        /// <summary>
        /// Locks the script element.
        /// </summary>
        public void Lock() => IsLocked = true;

        /// <summary>
        /// Unlocks the script element.
        /// </summary>
        public void Unlock() => IsLocked = false;

        /// <summary>
        /// Determines whether the script element is empty.
        /// </summary>
        /// <returns><see langword="true"/> if the script element is empty; otherwise, <see langword="false"/>.</returns>
        public abstract bool IsEmpty();
    }
}
