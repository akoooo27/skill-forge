Please review this legacy sample-allocation method for a lunar research lab. It looks correct at first glance, but the lab has had samples assigned after their usable window. What domain flaw do you see, and how would you correct it?

```csharp
bool CanAssign(Sample sample, DateTime now)
{
    return sample.Status == SampleStatus.Available
        && now <= sample.UseBy;
}

void Assign(Sample sample, Researcher researcher, DateTime now)
{
    if (CanAssign(sample, now))
    {
        sample.Status = SampleStatus.Assigned;
        sample.ResearcherId = researcher.Id;
    }
}
```
