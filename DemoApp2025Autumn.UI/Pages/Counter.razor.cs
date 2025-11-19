using DemoApp2025Autumn.UI.Services;
using Microsoft.AspNetCore.Components;

namespace DemoApp2025Autumn.UI.Pages;

public partial class Counter
{
    private int currentCount = 0;

    private void IncrementCount()
    {
        currentCount++;
    }
}