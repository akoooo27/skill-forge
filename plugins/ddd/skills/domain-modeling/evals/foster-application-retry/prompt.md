An animal shelter is adding foster applications. A person can apply for several dogs, but they can have only one application awaiting a decision for the same dog. They can apply again after withdrawing or being declined. Staff decide a specific application. A submitted form can be retried with the same submission ID after a timeout, and that retry must never create a new application. Review this proposed implementation and describe the changes you'd ask for.

submit(person, dog, submission_id):
    app = find_latest(person, dog)
    if app and app.status == 'waiting':
        return app
    return insert_application(person, dog, 'waiting')

decide(person, dog, outcome):
    app = find_latest(person, dog)
    app.status = outcome
    save(app)
