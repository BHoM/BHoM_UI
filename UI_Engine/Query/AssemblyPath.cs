/*
 * This file is part of the Buildings and Habitats object Model (BHoM)
 * Copyright (c) 2015 - 2027, the respective contributors. All rights reserved.
 *
 * Each contributor holds copyright over their respective contributions.
 * The project versioning (Git) records all such contribution source information.
 *                                           
 *                                                                              
 * The BHoM is free software: you can redistribute it and/or modify         
 * it under the terms of the GNU Lesser General Public License as published by  
 * the Free Software Foundation, either version 3.0 of the License, or          
 * (at your option) any later version.                                          
 *                                                                              
 * The BHoM is distributed in the hope that it will be useful,              
 * but WITHOUT ANY WARRANTY; without even the implied warranty of               
 * MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE. See the                 
 * GNU Lesser General Public License for more details.                          
 *                                                                            
 * You should have received a copy of the GNU Lesser General Public License     
 * along with this code. If not, see <https://www.gnu.org/licenses/lgpl-3.0.html>.      
 */

using BH.Engine.Base;
using BH.oM.Base.Attributes;
using BH.oM.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BH.Engine.UI
{
    public static partial class Query
    {
        /*************************************/
        /**** Public Methods              ****/
        /*************************************/

        [Description("Returns the best on-disk path for a BHoM assembly, preferring the runtime-specific subdirectory (netX.0\\ or netfx\\) over the flat folder.")]
        [Input("assemblyName", "Assembly name without extension, e.g. 'SQL_Adapter'.")]
        [Output("path", "Full path to the .dll file; the file may or may not exist.")]
        public static string AssemblyPath(string assemblyName)
        {
            string bhomFolder = BH.Engine.Base.Query.BHoMFolder();

            // First try to return an assembly from a runtime-specific folder 
            foreach (string subFolder in BH.Engine.UI.Query.SubFoldersForRuntime())
            {
                string runtimePath = Path.Combine(bhomFolder, subFolder, assemblyName + ".dll");
                if (File.Exists(runtimePath))
                    return runtimePath;
            }

            //Then  fallback to returning the assembly from the default rool folder
            return Path.Combine(bhomFolder, assemblyName + ".dll");
        }

        /*************************************/
    }
}








