using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;

public class Tenant : BasedAuditableEntity
{
  public string CompanyName { get; set; }
  public string SubDomain { get; set; }
  private bool IsActive { get; set;} = true;
}
