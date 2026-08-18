//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Threading.Tasks;
//using System.Reflection;
//using System.Dynamic;
//using System.Runtime.InteropServices;
//using Microsoft.Extensions.DependencyInjection;

//namespace SRMS.Data.Helpers
//{ 
//        public static class ChildFactory
//        {
//            public static Object Create(string childName,string nameSpace)
//            {
//                try
//                {
//                    // تحديد النطاق الذي يحتوي على الكلاسات
//                    string namespaceName = nameSpace;
//                    string fullClassName = namespaceName + "." + childName;

//                    // استخدام Reflection لإنشاء الكائن من الاسم
//                    Type shapeType = Type.GetType(fullClassName) ?? null;

//                    if (shapeType != null)
//                    {
//                        return Activator.CreateInstance(shapeType);
//                    }

//                    else
//                    {
//                        throw new Exception($"Class {childName} not found.");
//                    }
//                }

//                catch (Exception ex)
//                { 
//                    return ex;
//                }

//            }
//        }

//    }

