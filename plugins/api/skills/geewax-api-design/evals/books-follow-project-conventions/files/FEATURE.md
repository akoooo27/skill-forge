# SHELF-31: Books

The catalog web app and the warehouse service (both internal, deployed separately) need books.

A book has a title, an author, a publisher, a publication year, an ISBN, an optional description,
and whether it is currently in print.

- Staff add books, look one up, and edit the title and description.
- The web app lists books by author, by publisher, or by a range of publication years.
  The catalog will reach about 200,000 books.
- Staff mark a book out of print, and occasionally back in print.
- Books entered by mistake are deleted.
