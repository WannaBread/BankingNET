using FluentMigrator;
using Itmo.Dev.Platform.Postgres.Migrations;

namespace Lab5.Infrastructure.Migrations;

[Migration(1, "Initial")]
public class Initial : SqlMigration
{
    protected override string GetUpSql(IServiceProvider serviceProvider) =>
        """
        create type user_role as enum
        (
            'admin',
            'customer'
        );

        create type operation_type as enum
        (
            'withdraw',
            'deposit',
            'view'
        );

        create table users
        (
            user_id bigint primary key generated always as identity ,
            user_name text not null ,
            user_role user_role not null  ,
            user_pin text not null ,
            user_balance bigint not null
        );

        create table operations_history
        (
            operation_id bigint primary key generated always as identity ,
            user_id bigint not null ,
            operation_type operation_type not null ,
            amount integer not null ,
            operation_date timestamp not null 
        );

        create table admin_password
        (
            password text not null
        );
        
        insert into admin_password(password)
        values ('privet');
        """;

    protected override string GetDownSql(IServiceProvider serviceProvider) =>
        """
        drop table users;
        drop table operations_history;
        drop table admin_password;

        drop type user_role;
        drop type operation_type;
        """;
}