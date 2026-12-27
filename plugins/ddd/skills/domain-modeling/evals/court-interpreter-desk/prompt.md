At a court interpreter desk, there can be one current interpreter assignment per hearing. The desk may replace the interpreter before a hearing starts. Each replacement must retain the previous interpreter and the reason. The reason must be nonblank. Hearing start and replacement commands for a hearing are already serialized. This is our inline handler:

  def replace(hearing, new_interpreter, reason):
      hearing.interpreter = new_interpreter
      hearing.history.append((hearing.interpreter, reason))
      save(hearing)

How would you refactor this so the hearing owns the replacement rules? Sketch the operation and where persistence happens. Keep it under 360 words.
