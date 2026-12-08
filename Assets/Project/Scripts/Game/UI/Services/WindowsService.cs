// using System;
// using System.Collections.Generic;
// using Project.Scripts.Game.UI.Controllers;
// using Zenject;
//
// namespace Project.Scripts.Game.UI.Services
// {
//     public sealed class WindowsService : IInitializable, IDisposable
//     {
//         private readonly List<IUIController> _controllers;
//
//         public WindowsService(List<IUIController> controllers)
//         {
//             _controllers = controllers;
//         }
//
//         public void Initialize()
//         {
//             foreach (var controller in _controllers) 
//                 controller.Initialize();
//         }
//
//         public void Dispose()
//         {
//             foreach (var controller in _controllers) 
//                 controller.Dispose();
//         }
//         
//         public void Show<>
//     }
// }